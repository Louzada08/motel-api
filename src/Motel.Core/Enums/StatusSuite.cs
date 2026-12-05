namespace Motel.Core.Enums;

/// <summary>
/// Situação da suíte. No banco legado é gravada como código de 2 letras (coluna TST_STATUS).
/// Ciclo normal: Livre → Ocupada → AguardandoVistoria → AguardandoLimpeza → Limpando → Livre.
/// </summary>
public enum StatusSuite
{
    /// <summary>LV</summary>
    Livre,
    /// <summary>OC</summary>
    Ocupada,
    /// <summary>AV</summary>
    AguardandoVistoria,
    /// <summary>AL</summary>
    AguardandoLimpeza,
    /// <summary>LP</summary>
    Limpando,
    /// <summary>MA</summary>
    EmManutencao
}
