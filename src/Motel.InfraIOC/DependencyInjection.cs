using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Motel.Application;
using Motel.Application.Autenticacao;
using Motel.Application.Common;
using Motel.Core.Interfaces;
using Motel.Infra.Persistence;
using Motel.Infra.Repositories;
using Motel.Infra.Seguranca;

namespace Motel.InfraIOC;

/// <summary>Raiz de composição: registra Application, Infra e segurança.</summary>
public static class DependencyInjection
{
    public const string ConnectionStringName = "MotelDb";

    /// <summary>Atendimento do dia a dia (suítes, OS, caixa): atendente ou administrador.</summary>
    public const string PoliticaAtendimento = "Atendimento";

    /// <summary>Cadastros e configurações: só administrador.</summary>
    public const string PoliticaAdministracao = "Administracao";

    public static IServiceCollection AddMotel(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddMotelApplication();
        services.AddMotelPersistencia(configuration);
        services.AddMotelSeguranca(configuration);
        return services;
    }

    private static void AddMotelPersistencia(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(ConnectionStringName);
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException(
                $"Connection string '{ConnectionStringName}' não configurada. Use user-secrets ou a variável de ambiente ConnectionStrings__{ConnectionStringName}.");

        services.AddDbContext<MotelDbContext>(opcoes =>
            opcoes.UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure(3)));

        services.AddOptions<TabelaPrecoOptions>().Bind(configuration.GetSection(TabelaPrecoOptions.Secao));

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<ICategoriaRepository, CategoriaRepository>();
        services.AddScoped<IProdutoRepository, ProdutoRepository>();
        services.AddScoped<ISuiteRepository, SuiteRepository>();
        services.AddScoped<IOrdemServicoRepository, OrdemServicoRepository>();
        services.AddScoped<ICaixaRepository, CaixaRepository>();
        services.AddScoped<IParametrosRepository, ParametrosRepository>();
        services.AddScoped<ITabelaPrecoRepository, TabelaPrecoRepository>();
        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
    }

    private static void AddMotelSeguranca(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<SegurancaOptions>()
            .Bind(configuration.GetSection(SegurancaOptions.Secao))
            .ValidateDataAnnotations()
            .ValidateOnStart();
        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.Secao))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddSingleton<ISenhaHasher, SenhaHasher>();
        services.AddSingleton<IGeradorToken, JwtGeradorToken>();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtOptions>>((bearer, jwt) =>
            {
                bearer.MapInboundClaims = false;
                bearer.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidIssuer = jwt.Value.Emissor,
                    ValidAudience = jwt.Value.Audiencia,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Value.ChaveSecreta)),
                    ValidateIssuerSigningKey = true,
                    ClockSkew = TimeSpan.FromMinutes(1),
                    NameClaimType = "name",
                    RoleClaimType = System.Security.Claims.ClaimTypes.Role,
                };
            });

        services.AddAuthorizationBuilder()
            .AddPolicy(PoliticaAtendimento, p => p.RequireRole(Perfis.Atendente, Perfis.Administrador))
            .AddPolicy(PoliticaAdministracao, p => p.RequireRole(Perfis.Administrador));
    }
}
