namespace Motel.Core.Entities;

/// <summary>Grupo de acesso (TB_LOGIN_GROUP).</summary>
public sealed class GrupoUsuario
{
    public string Nome { get; private set; } = string.Empty;
    public bool Administrador { get; private set; }
    /// <summary>LOGIN_GROUP_IS_ATTENDANT aceita NULL no banco legado.</summary>
    public bool? Atendente { get; private set; }

    private GrupoUsuario() { }
}
