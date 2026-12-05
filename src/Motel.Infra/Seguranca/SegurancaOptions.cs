using System.ComponentModel.DataAnnotations;

namespace Motel.Infra.Seguranca;

public sealed class SegurancaOptions
{
    public const string Secao = "Seguranca";

    /// <summary>
    /// Quando true (padrão), regrava em PBKDF2 a senha legada de quem fizer login com sucesso.
    /// Exige LOGIN_USER_PASSWORD varchar(200), criada por database/scripts/001_aumentar_coluna_senha.sql.
    /// O sistema Web Forms foi descontinuado; senhas migradas não funcionam mais nele.
    /// </summary>
    public bool MigrarSenhasLegadas { get; set; } = true;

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
