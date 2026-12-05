using Motel.Core.Common;
using Motel.Core.Enums;

namespace Motel.Core.Entities;

/// <summary>
/// Suíte (TB_SUITE). Controla o ciclo de status; cada transição verifica o status atual.
/// </summary>
public sealed class Suite
{
    public short Id { get; private set; }
    public string? Caracteristica { get; private set; }
    public short? CategoriaId { get; private set; }
    public Categoria? Categoria { get; private set; }
    public StatusSuite Status { get; private set; }
    /// <summary>Número da OS em andamento (TST_OS). Zero quando não há OS.</summary>
    public int OrdemServicoAtualId { get; private set; }
    public short SuiteTransferidaId { get; private set; }
    /// <summary>Posição no painel (TST_CELULA).</summary>
    public string? Celula { get; private set; }

    private Suite() { }

    public static Suite Criar(short id, short categoriaId, string? celula = null, string? caracteristica = null)
    {
        if (id <= 0)
            throw new RegraNegocioException("O número da suíte deve ser maior que zero.");

        return new Suite
        {
            Id = id,
            CategoriaId = Guard.Positivo(categoriaId, "Categoria"),
            Celula = Guard.TextoOpcional(celula, "Célula", 2),
            Caracteristica = Guard.TextoOpcional(caracteristica, "Característica", 10),
            Status = StatusSuite.Livre,
        };
    }

    public bool PossuiOrdemServico => OrdemServicoAtualId > 0;

    public bool EstaLivre => Status == StatusSuite.Livre;

    public void Ocupar(long ordemServicoId)
    {
        ExigirStatus(StatusSuite.Livre, "abrir uma ordem de serviço");
        if (ordemServicoId <= 0)
            throw new RegraNegocioException("Ordem de serviço inválida.");

        OrdemServicoAtualId = checked((int)ordemServicoId);
        Status = StatusSuite.Ocupada;
    }

    /// <summary>Cliente pediu a conta: a suíte fica aguardando vistoria.</summary>
    public void SolicitarSaida()
    {
        ExigirStatus(StatusSuite.Ocupada, "solicitar a saída");
        Status = StatusSuite.AguardandoVistoria;
    }

    /// <summary>Desfaz a solicitação de saída (cliente continuou na suíte).</summary>
    public void Reabrir()
    {
        ExigirStatus(StatusSuite.AguardandoVistoria, "reabrir");
        Status = StatusSuite.Ocupada;
    }

    public void ConcluirVistoria()
    {
        ExigirStatus(StatusSuite.AguardandoVistoria, "concluir a vistoria");
        Status = StatusSuite.AguardandoLimpeza;
    }

    /// <summary>
    /// Após o pagamento da OS: vai para limpeza se o motel controla limpeza; senão, é liberada.
    /// </summary>
    public void ConcluirAtendimento(bool controlaLimpeza)
    {
        if (Status is not (StatusSuite.Ocupada or StatusSuite.AguardandoVistoria or StatusSuite.AguardandoLimpeza))
            throw new RegraNegocioException($"Suíte {Id} não tem atendimento em andamento (status: {Status}).");

        SuiteTransferidaId = 0;
        if (controlaLimpeza)
        {
            Status = StatusSuite.AguardandoLimpeza;
            return;
        }

        Status = StatusSuite.Livre;
        OrdemServicoAtualId = 0;
    }

    public void IniciarLimpeza()
    {
        ExigirStatus(StatusSuite.AguardandoLimpeza, "iniciar a limpeza");
        Status = StatusSuite.Limpando;
    }

    public void Liberar()
    {
        ExigirStatus(StatusSuite.Limpando, "liberar");
        Status = StatusSuite.Livre;
        OrdemServicoAtualId = 0;
    }

    public void ColocarEmManutencao()
    {
        ExigirStatus(StatusSuite.Livre, "colocar em manutenção");
        Status = StatusSuite.EmManutencao;
    }

    public void RetirarDaManutencao()
    {
        ExigirStatus(StatusSuite.EmManutencao, "retirar da manutenção");
        Status = StatusSuite.Livre;
    }

    private void ExigirStatus(StatusSuite esperado, string acao)
    {
        if (Status != esperado)
            throw new RegraNegocioException(
                $"Não é possível {acao}: a suíte {Id} está com status {Status} (esperado: {esperado}).");
    }
}
