using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Motel.Core.Enums;

namespace Motel.Infra.Persistence.Configurations;

/// <summary>Conversões entre os códigos gravados no banco legado e os tipos do domínio.</summary>
internal static class Conversores
{
    public static readonly ValueConverter<StatusSuite, string> StatusSuite = new(
        status => ParaCodigo(status),
        codigo => DeCodigo(codigo));

    public static readonly ValueConverter<NaturezaLancamento, string> Natureza = new(
        natureza => natureza == NaturezaLancamento.Debito ? "D" : "C",
        codigo => codigo == "D" ? NaturezaLancamento.Debito : NaturezaLancamento.Credito);

    /// <summary>Colunas varchar(1) com 'S'/'N'.</summary>
    public static readonly ValueConverter<bool, string> SimNao = new(
        valor => valor ? "S" : "N",
        codigo => codigo == "S");

    private static string ParaCodigo(StatusSuite status) => status switch
    {
        Core.Enums.StatusSuite.Livre => "LV",
        Core.Enums.StatusSuite.Ocupada => "OC",
        Core.Enums.StatusSuite.AguardandoVistoria => "AV",
        Core.Enums.StatusSuite.AguardandoLimpeza => "AL",
        Core.Enums.StatusSuite.Limpando => "LP",
        Core.Enums.StatusSuite.EmManutencao => "MA",
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, null),
    };

    private static StatusSuite DeCodigo(string codigo) => codigo.Trim().ToUpperInvariant() switch
    {
        "OC" => Core.Enums.StatusSuite.Ocupada,
        "AV" => Core.Enums.StatusSuite.AguardandoVistoria,
        "AL" => Core.Enums.StatusSuite.AguardandoLimpeza,
        "LP" => Core.Enums.StatusSuite.Limpando,
        "MA" => Core.Enums.StatusSuite.EmManutencao,
        _ => Core.Enums.StatusSuite.Livre,
    };
}
