using Microsoft.AspNetCore.Http;
using Serilog.Context;

namespace Motel.Logs;

/// <summary>
/// Lê ou gera o cabeçalho X-Correlation-Id, devolve na resposta e inclui em todos os logs da requisição.
/// </summary>
public sealed class CorrelationIdMiddleware(RequestDelegate proximo)
{
    public const string Cabecalho = "X-Correlation-Id";
    private const int TamanhoMaximo = 64;

    public async Task InvokeAsync(HttpContext contexto)
    {
        ArgumentNullException.ThrowIfNull(contexto);

        var recebido = contexto.Request.Headers[Cabecalho].ToString();
        var correlationId = string.IsNullOrWhiteSpace(recebido) || recebido.Length > TamanhoMaximo
            ? contexto.TraceIdentifier
            : recebido;

        contexto.TraceIdentifier = correlationId;
        contexto.Response.OnStarting(() =>
        {
            contexto.Response.Headers[Cabecalho] = correlationId;
            return Task.CompletedTask;
        });

        using (LogContext.PushProperty("CorrelationId", correlationId))
        {
            await proximo(contexto);
        }
    }
}
