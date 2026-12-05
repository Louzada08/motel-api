using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Motel.Core.Enums;
using Motel.Core.Interfaces;
using Motel.Core.Pricing;
using Motel.Infra.Persistence;
using Motel.Infra.Persistence.Modelos;

namespace Motel.Infra.Repositories;

public sealed class TabelaPrecoOptions
{
    public const string Secao = "TabelaPreco";

    /// <summary>
    /// Mesmo valor do @@DATEFIRST do SQL Server usado pelo legado (7 = domingo é o dia 1; 1 = segunda é o dia 1).
    /// TB_PERIODO.PER_DIA_SEMANA_INI/FIN foram cadastrados nessa numeração.
    /// </summary>
    public int PrimeiroDiaDaSemana { get; set; } = 7;
}

/// <summary>Reproduz a procedure USP_TABELA_PRECO em LINQ.</summary>
public sealed class TabelaPrecoRepository(MotelDbContext contexto, IOptions<TabelaPrecoOptions> opcoes) : ITabelaPrecoRepository
{
    public async Task<IReadOnlyList<FaixaPreco>> ObterFaixasAsync(short categoriaId, DateTime entrada, TipoPeriodo tipo,
        CancellationToken cancellationToken = default)
    {
        var diaSemana = (short)DiaDaSemanaSql(entrada.DayOfWeek, opcoes.Value.PrimeiroDiaDaSemana);
        var tipoMinimo = (short)tipo;

        var linhas = await (
                from periodo in contexto.Periodos.AsNoTracking()
                join preco in contexto.Precos.AsNoTracking() on periodo.Id equals preco.PeriodoId
                where periodo.CategoriaId == categoriaId
                      && periodo.TipoPeriodo >= tipoMinimo
                      && diaSemana >= periodo.DiaSemanaInicial
                      && diaSemana <= periodo.DiaSemanaFinal
                orderby preco.PeriodoId, preco.Id
                select new { periodo, preco })
            .ToListAsync(cancellationToken);

        // Filtro por horário em memória, com a mesma regra da procedure (BETWEEN, sem passar da meia-noite).
        var horaEntrada = new TimeSpan(entrada.Hour, entrada.Minute, entrada.Second);
        return linhas
            .Where(l => horaEntrada >= HoraDoDia(l.periodo.HoraInicial) && horaEntrada <= HoraDoDia(l.periodo.HoraFinal))
            .Select(l => ParaFaixa(l.periodo, l.preco))
            .ToList();
    }

    internal static int DiaDaSemanaSql(DayOfWeek dia, int primeiroDia)
        => ((int)dia - primeiroDia % 7 + 7) % 7 + 1;

    private static FaixaPreco ParaFaixa(PeriodoModelo periodo, PrecoModelo preco)
    {
        var (permanencia, valor, intervalo, valorAdicional) = FaixaPreco.ResolverPromocao(
            HoraDoDia(preco.Permanencia), preco.ValorPermanencia, HoraDoDia(preco.IntervaloAdicional), preco.ValorAdicional,
            HoraDoDiaOuNulo(preco.PermanenciaPromocao), preco.ValorPermanenciaPromocao,
            HoraDoDiaOuNulo(preco.IntervaloAdicionalPromocao), preco.ValorAdicionalPromocao);

        return new FaixaPreco
        {
            NomeRegra = periodo.NomeRegra ?? "NORMAL",
            PeriodoFixo = periodo.PeriodoFixo,
            Tolerancia = HoraDoDiaOuNulo(periodo.Tolerancia) ?? TimeSpan.Zero,
            ValorPernoite = periodo.ValorPernoite ?? 0,
            ValorDiaria = periodo.ValorDiaria ?? 0,
            PeriodoMinimo = LerPeriodoMinimo(preco.PeriodoMinimo),
            HoraInicial = HoraDoDia(preco.HoraInicial),
            HoraFinal = HoraDoDia(preco.HoraFinal),
            Permanencia = permanencia,
            ValorPermanencia = valor,
            IntervaloAdicional = intervalo,
            ValorAdicional = valorAdicional,
        };
    }

    /// <summary>PRE_PERIODO_MINIMO é texto ("HH:MM:SS"). Valor inválido é tratado como zero.</summary>
    private static TimeSpan LerPeriodoMinimo(string? valor)
        => TimeSpan.TryParse(valor, CultureInfo.InvariantCulture, out var periodo) ? periodo : TimeSpan.Zero;

    private static TimeSpan HoraDoDia(DateTime valor) => new(valor.Hour, valor.Minute, valor.Second);

    private static TimeSpan? HoraDoDiaOuNulo(DateTime? valor) => valor is { } v ? HoraDoDia(v) : null;
}
