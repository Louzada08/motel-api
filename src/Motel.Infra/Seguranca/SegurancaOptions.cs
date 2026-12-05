using System.ComponentModel.DataAnnotations;

namespace Motel.Infra.Seguranca;

public sealed class SegurancaOptions
{
    public const string Secao = "Seguranca";

    /// <summary>
    /// Quando true, regrava em PBKDF2 a senha legada de quem fizer login com sucesso.
    /// Exige LOGIN_USER_PASSWORD com pelo menos 100 caracteres. Depois de migrado, o usuário
    /// não entra mais no sistema WebForms antigo.
    /// </summary>
    public bool MigrarSenhasLegadas { get; set; }

    [Range(100_000, 2_000_000)]
    public int IteracoesPbkdf2 { get; set; } = 210_000;
}

public sealed class JwtOptions
{
    public const string Secao = "Jwt";

    [Required]
    public string Emissor { get; set; } = string.Empty;

    [Required]
    public string Audiencia { get; set; } = string.Empty;

    /// <summary>Pelo menos 32 caracteres. Configure via user-secrets ou variável de ambiente, nunca no appsettings.</summary>
    [Required, MinLength(32)]
    public string ChaveSecreta { get; set; } = string.Empty;

    [Range(5, 1440)]
    public int ExpiracaoMinutos { get; set; } = 480;
}
