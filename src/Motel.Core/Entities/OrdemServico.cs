using Motel.Core.Common;

namespace Motel.Core.Entities;

/// <summary>
/// Ordem de serviço (TB_OS): a estadia do cliente em uma suíte, com consumo e pagamento.
/// </summary>
public sealed class OrdemServico
{
    private const int TamanhoDescricaoTabela = 40;
    private readonly List<ItemOrdemServico> _itens = [];

    public long Id { get; private set; }
    public short? SuiteId { get; private set; }
    public DateTime? Entrada { get; private set; }
    public DateTime? Saida { get; private set; }
    public decimal? TotalUso { get; private set; }
    public decimal? TotalConsumo { get; private set; }
    public decimal? Desconto { get; private set; }
    public decimal? Acrescimo { get; private set; }
    public decimal? TotalPago { get; private set; }
    public decimal? Troco { get; private set; }
    public decimal? Deposito { get; private set; }
    public decimal? ValorIncidente { get; private set; }
    public string? Ocorrencia { get; private set; }
    // OSV_OS_FECHADA e OSV_VAIPERNOITAR são smallint NULL no banco legado (0/1).
    private short? _fechada;
    private short? _vaiPernoitar;

    public bool Fechada => _fechada == 1;
    public string? Cliente { get; private set; }
    public string? Placa { get; private set; }
    public string? Veiculo { get; private set; }
    public bool VaiPernoitar => _vaiPernoitar == 1;
    public string? DescricaoTabelaPreco { get; private set; }
    public long? UsuarioVistoriaId { get; private set; }
    public long? UsuarioLimpezaId { get; private set; }
    public DateTime? InicioLimpeza { get; private set; }
    public DateTime? FimLimpeza { get; private set; }
    public decimal Dinheiro { get; private set; }
    public decimal CartaoDebito { get; private set; }
    public decimal CartaoCredito { get; private set; }
    public decimal Cortesia { get; private set; }
    public decimal Carteira { get; private set; }
    public string? Turno { get; private set; }
    public string? CaixaId { get; private set; }
    public long UsuarioId { get; private set; }

    public IReadOnlyCollection<ItemOrdemServico> Itens => _itens.AsReadOnly();

    private OrdemServico() { }

    public static OrdemServico Abrir(short suiteId, DateTime entrada, string caixaId, string? turno, long usuarioId,
        string? placa = null, string? veiculo = null, string? cliente = null, bool vaiPernoitar = false)
    {
        return new OrdemServico
        {
            SuiteId = suiteId,
            Entrada = entrada,
            CaixaId = caixaId,
            Turno = turno,
            UsuarioId = usuarioId,
            Placa = Guard.TextoOpcional(placa, "Placa", 8)?.ToUpperInvariant(),
            Veiculo = Guard.TextoOpcional(veiculo, "Veículo", 15),
            Cliente = Guard.TextoOpcional(cliente, "Cliente", 30),
            _vaiPernoitar = vaiPernoitar ? (short)1 : (short)0,
            _fechada = 0,
            TotalUso = 0,
            TotalConsumo = 0,
            Desconto = 0,
            Acrescimo = 0,
            TotalPago = 0,
            Troco = 0,
            Deposito = 0,
            ValorIncidente = 0,
        };
    }

    /// <summary>Uso + consumo + incidentes, antes de descontos, acréscimos e depósito.</summary>
    public decimal Subtotal => (TotalUso ?? 0) + (TotalConsumo ?? 0) + (ValorIncidente ?? 0);

    public decimal CalcularValorAPagar(decimal cortesia = 0, decimal desconto = 0, decimal acrescimo = 0)
        => Subtotal - cortesia + acrescimo - desconto - (Deposito ?? 0);

    public void AdicionarItem(Produto produto, short quantidade)
    {
        ArgumentNullException.ThrowIfNull(produto);
        ExigirAberta();
        Guard.Positivo(quantidade, "Quantidade");

        var item = _itens.SingleOrDefault(i => i.ProdutoId == produto.Id);
        if (item is null)
        {
            item = new ItemOrdemServico(Id, produto.Id, produto.Valor);
            _itens.Add(item);
        }

        item.Adicionar(quantidade);
        TotalConsumo = (TotalConsumo ?? 0) + quantidade * item.ValorUnitario;
    }

    public void RemoverItem(short produtoId, short quantidade)
    {
        ExigirAberta();
        Guard.Positivo(quantidade, "Quantidade");

        var item = _itens.SingleOrDefault(i => i.ProdutoId == produtoId)
            ?? throw new RegraNegocioException($"O produto {produtoId} não está lançado na OS {Id}.");

        item.Remover(quantidade);
        TotalConsumo = (TotalConsumo ?? 0) - quantidade * item.ValorUnitario;
        if (item.Quantidade == 0)
            _itens.Remove(item);
    }

    /// <summary>Registra a saída do cliente com o valor de uso calculado pela tabela de preços.</summary>
    public void RegistrarSaida(DateTime saida, decimal valorUso, string? descricaoTabela)
    {
        ExigirAberta();
        if (Entrada is { } entrada && saida < entrada)
            throw new RegraNegocioException("A data de saída não pode ser anterior à entrada.");

        Saida = saida;
        TotalUso = Guard.NaoNegativo(valorUso, "Valor de uso");
        DescricaoTabelaPreco = descricaoTabela is { Length: > TamanhoDescricaoTabela }
            ? descricaoTabela[..TamanhoDescricaoTabela]
            : descricaoTabela;
    }

    public void CancelarSaida()
    {
        ExigirAberta();
        Saida = null;
        TotalUso = 0;
        DescricaoTabelaPreco = null;
    }

    public void RegistrarVistoria(long usuarioId) => UsuarioVistoriaId = usuarioId;

    public void RegistrarInicioLimpeza(long usuarioId, DateTime inicio)
    {
        UsuarioLimpezaId = usuarioId;
        InicioLimpeza = inicio;
    }

    public void RegistrarFimLimpeza(long usuarioId, DateTime fim)
    {
        UsuarioLimpezaId ??= usuarioId;
        FimLimpeza = fim;
    }

    /// <summary>
    /// Recebe o pagamento e fecha a OS. Retorna o troco, que só pode sair do dinheiro recebido.
    /// </summary>
    public decimal ReceberPagamento(Pagamento pagamento, string caixaId, string? turno, long usuarioId)
    {
        ArgumentNullException.ThrowIfNull(pagamento);
        ExigirAberta();
        if (Saida is null)
            throw new RegraNegocioException("Registre a saída do cliente antes de receber o pagamento.");

        var valorAPagar = CalcularValorAPagar(pagamento.Cortesia, pagamento.Desconto, pagamento.Acrescimo);
        if (valorAPagar < 0)
            throw new RegraNegocioException("Descontos e cortesia não podem ser maiores que o valor da OS.");
        if (pagamento.TotalRecebido < valorAPagar)
            throw new RegraNegocioException(
                $"Valor recebido ({pagamento.TotalRecebido:N2}) é menor que o valor a pagar ({valorAPagar:N2}).");

        var troco = pagamento.TotalRecebido - valorAPagar;
        if (troco > pagamento.Dinheiro)
            throw new RegraNegocioException("O troco não pode ser maior que o valor recebido em dinheiro.");

        // Mesma regra do sistema legado: o uso gravado já inclui incidentes e desconta a cortesia.
        TotalUso = (TotalUso ?? 0) + (ValorIncidente ?? 0) - pagamento.Cortesia;
        Dinheiro += pagamento.Dinheiro - troco;
        CartaoDebito += pagamento.CartaoDebito;
        CartaoCredito += pagamento.CartaoCredito;
        Carteira += pagamento.Carteira;
        Cortesia = pagamento.Cortesia;
        Desconto = pagamento.Desconto;
        Acrescimo = pagamento.Acrescimo;
        TotalPago = (TotalPago ?? 0) + pagamento.TotalRecebido;
        Troco = troco;
        CaixaId = caixaId;
        Turno = turno;
        UsuarioId = usuarioId;
        _fechada = 1;

        return troco;
    }

    private void ExigirAberta()
    {
        if (Fechada)
            throw new RegraNegocioException($"A OS {Id} já está fechada.");
    }
}
