namespace Motel.Core.Entities;

/// <summary>Usuário do sistema (TB_LOGIN_USER).</summary>
public sealed class Usuario
{
    public long Id { get; private set; }
    public string Login { get; private set; } = string.Empty;
    public string Nome { get; private set; } = string.Empty;
    public string SenhaHash { get; private set; } = string.Empty;
    public string? Email { get; private set; }
    public string? Turno { get; private set; }
    public string NomeGrupo { get; private set; } = string.Empty;
    public GrupoUsuario? Grupo { get; private set; }

    private Usuario() { }

    public void AlterarSenhaHash(string novoHash)
    {
        if (string.IsNullOrWhiteSpace(novoHash))
            throw new ArgumentException("Hash de senha inválido.", nameof(novoHash));
        SenhaHash = novoHash;
    }
}
