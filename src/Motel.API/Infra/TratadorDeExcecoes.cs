using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Motel.Application.Autenticacao;
using Motel.Application.Common;
using Motel.Core.Common;

namespace Motel.API.Infra;

/// <summary>
/// Converte exceções em ProblemDetails (RFC 9457). Regra de negócio → 422, não encontrado → 404,
/// credenciais → 401, conflito de gravação → 409, demais → 500 sem expor detalhes internos.
/// </summary>
public sealed partial class TratadorDeExcecoes(IProblemDetailsService problemDetails, ILogger<TratadorDeExcecoes> logger)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (status, titulo, detalhe) = exception switch
        {
            RegraNegocioException e => (StatusCodes.Status422UnprocessableEntity, "Regra de negócio violada", e.Message),
            NaoEncontradoException e => (StatusCodes.Status404NotFound, "Recurso não encontrado", e.Message),
            CredenciaisInvalidasException e => (StatusCodes.Status401Unauthorized, "Não autorizado", e.Message),
            DbUpdateConcurrencyException => (StatusCodes.Status409Conflict, "Conflito",
                "O registro foi alterado por outro usuário. Recarregue e tente novamente."),
            _ => (StatusCodes.Status500InternalServerError, "Erro interno",
                "Ocorreu um erro inesperado. Informe o código de correlação ao suporte."),
        };

        if (status >= StatusCodes.Status500InternalServerError)
            LogErroInesperado(logger, exception);
        else
            LogFalhaEsperada(logger, status, exception.Message);

        httpContext.Response.StatusCode = status;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Status = status,
                Title = titulo,
                Detail = detalhe,
                Extensions = { ["correlationId"] = httpContext.TraceIdentifier },
            },
        });
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "Erro não tratado na requisição")]
    private static partial void LogErroInesperado(ILogger logger, Exception exception);

    [LoggerMessage(Level = LogLevel.Information, Message = "Requisição recusada ({Status}): {Motivo}")]
    private static partial void LogFalhaEsperada(ILogger logger, int status, string motivo);
}
