using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Serilog;
using Serilog.Events;

namespace Motel.Logs;

public static class LogsExtensions
{
    private const string Modelo =
        "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj} {Properties:j}{NewLine}{Exception}";

    /// <summary>Logger usado antes de o host subir, para registrar falhas de inicialização.</summary>
    public static void CriarLoggerInicial()
    {
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .WriteTo.Console(formatProvider: CultureInfo.InvariantCulture)
            .CreateBootstrapLogger();
    }

    /// <summary>
    /// Serilog lido da seção "Serilog" do appsettings. Sem configuração, grava no console e num arquivo
    /// diário em logs/ (30 dias).
    /// </summary>
    public static IHostApplicationBuilder AddMotelLogs(this IHostApplicationBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        var temConfiguracao = builder.Configuration.GetSection("Serilog").Exists();

        builder.Services.AddSerilog((servicos, configuracao) =>
        {
            configuracao
                .ReadFrom.Configuration(builder.Configuration)
                .ReadFrom.Services(servicos)
                .Enrich.FromLogContext()
                .Enrich.WithProperty("Aplicacao", builder.Environment.ApplicationName);

            if (!temConfiguracao)
            {
                configuracao
                    .MinimumLevel.Information()
                    .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)
                    .MinimumLevel.Override("Microsoft.EntityFrameworkCore.Database.Command", LogEventLevel.Warning)
                    .WriteTo.Console(outputTemplate: Modelo, formatProvider: CultureInfo.InvariantCulture)
                    .WriteTo.File("logs/motel-.log", rollingInterval: RollingInterval.Day,
                        retainedFileCountLimit: 30, formatProvider: CultureInfo.InvariantCulture, outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} " + Modelo);
            }
        });

        return builder;
    }

    /// <summary>Correlation id e uma linha de log por requisição, com usuário e tempo de resposta.</summary>
    public static IApplicationBuilder UseMotelLogs(this IApplicationBuilder app)
    {
        ArgumentNullException.ThrowIfNull(app);
        app.UseMiddleware<CorrelationIdMiddleware>();
        app.UseSerilogRequestLogging(opcoes =>
        {
            opcoes.MessageTemplate = "HTTP {RequestMethod} {RequestPath} respondeu {StatusCode} em {Elapsed:0.0} ms";
            opcoes.EnrichDiagnosticContext = (diagnostico, contexto) =>
            {
                diagnostico.Set("Usuario", contexto.User.FindFirstValue("sub") ?? "anônimo");
                diagnostico.Set("ClientIp", contexto.Connection.RemoteIpAddress?.ToString());
            };
        });
        return app;
    }
}
