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

    public static Usuario Criar(string login, string nome, string senhaHash, string nomeGrupo)
    {
        var usuario = new Usuario
        {
            Login = Common.Guard.TextoObrigatorio(login, "Login", 40),
            Nome = Common.Guard.TextoObrigatorio(nome, "Nome", 60),
            NomeGrupo = Common.Guard.TextoObrigatorio(nomeGrupo, "Grupo", 60),
        };
        usuario.AlterarSenhaHash(senhaHash);
        return usuario;
    }

    public void AlterarSenhaHash(string novoHash)
    {
        if (string.IsNullOrWhiteSpace(novoHash))
            throw new ArgumentException("Hash de senha inválido.", nameof(novoHash));
        SenhaHash = novoHash;
    }
}
