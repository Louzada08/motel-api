using System.Globalization;
using Motel.Application.Common;

namespace Motel.API.Infra;

/// <summary>Usuário do token JWT da requisição.</summary>
public sealed class UsuarioAtual(IHttpContextAccessor accessor) : IUsuarioAtual
{
    public long Id =>
        long.TryParse(accessor.HttpContext?.User.FindFirst("sub")?.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var id)
            ? id
            : throw new InvalidOperationException("Não há usuário autenticado na requisição.");

    public string Nome => accessor.HttpContext?.User.FindFirst("name")?.Value ?? string.Empty;
}
