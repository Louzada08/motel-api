using System.ComponentModel.DataAnnotations;
using Motel.Core.Entities;
using Motel.Core.Enums;

namespace Motel.Application.Suites;

public sealed record SuitePainelDto(
    short Id, string? Celula, string? Categoria, string? Abreviatura, string? Caracteristica, StatusSuite Status,
    long? OrdemServicoId, DateTime? Entrada, DateTime? Saida, decimal? TotalConsumo, bool? VaiPernoitar)
{
    public static SuitePainelDto De(Suite suite, OrdemServico? os) => new(
        suite.Id, suite.Celula, suite.Categoria?.Nome, suite.Categoria?.Abreviatura, suite.Caracteristica, suite.Status,
        os?.Id, os?.Entrada, os?.Saida, os?.TotalConsumo, os?.VaiPernoitar);
}

public sealed record AbrirOrdemServicoRequest(
    [MaxLength(8)] string? Placa,
    [MaxLength(15)] string? Veiculo,
    [MaxLength(30)] string? Cliente,
    bool VaiPernoitar);

public sealed record SolicitarSaidaRequest(TipoPeriodo? TipoPeriodo);

public sealed record OperacaoSuiteDto(short SuiteId, StatusSuite Status, long? OrdemServicoId);
