using System.Globalization;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Motel.Application.Autenticacao;
using Motel.Core.Entities;

namespace Motel.Infra.Seguranca;

public sealed class JwtGeradorToken(IOptions<JwtOptions> opcoes, TimeProvider relogio) : IGeradorToken
{
    public TokenResponse Gerar(Usuario usuario, IReadOnlyList<string> perfis)
    {
        ArgumentNullException.ThrowIfNull(usuario);
        ArgumentNullException.ThrowIfNull(perfis);
        var config = opcoes.Value;
        var expiraEm = relogio.GetUtcNow().UtcDateTime.AddMinutes(config.ExpiracaoMinutos);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, usuario.Id.ToString(CultureInfo.InvariantCulture)),
            new(JwtRegisteredClaimNames.UniqueName, usuario.Login),
            new(JwtRegisteredClaimNames.Name, usuario.Nome),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        };
        claims.AddRange(perfis.Select(p => new Claim(ClaimTypes.Role, p)));

        var descritor = new SecurityTokenDescriptor
        {
            Issuer = config.Emissor,
            Audience = config.Audiencia,
            Subject = new ClaimsIdentity(claims),
            Expires = expiraEm,
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config.ChaveSecreta)), SecurityAlgorithms.HmacSha256),
        };

        var token = new JsonWebTokenHandler().CreateToken(descritor);
        return new TokenResponse(token, expiraEm, usuario.Nome, perfis);
    }
}
