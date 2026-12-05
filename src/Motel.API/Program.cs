using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using Motel.API.Infra;
using Motel.Application.Common;
using Motel.InfraIOC;
using Motel.Logs;
using Serilog;

LogsExtensions.CriarLoggerInicial();

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.AddMotelLogs();
    builder.Services.AddMotel(builder.Configuration);

    builder.Services.AddHttpContextAccessor();
    builder.Services.AddScoped<IUsuarioAtual, UsuarioAtual>();

    builder.Services
        .AddControllers()
        .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
    builder.Services.AddProblemDetails();
    builder.Services.AddExceptionHandler<TratadorDeExcecoes>();
    builder.Services.AddOpenApi(o => o.AddDocumentTransformer<OpenApiBearerTransformer>());
    builder.Services.AddHealthChecks();

    builder.Services.AddRateLimiter(opcoes =>
    {
        opcoes.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
        opcoes.AddPolicy(Program.PoliticaLimiteLogin, contexto => RateLimitPartition.GetFixedWindowLimiter(
            contexto.Connection.RemoteIpAddress?.ToString() ?? "desconhecido",
            _ => new FixedWindowRateLimiterOptions { PermitLimit = 5, Window = TimeSpan.FromMinutes(1) }));
    });

    var origensPermitidas = builder.Configuration.GetSection("Cors:Origens").Get<string[]>() ?? [];
    builder.Services.AddCors(o => o.AddDefaultPolicy(p => p
        .WithOrigins(origensPermitidas)
        .AllowAnyHeader()
        .AllowAnyMethod()
        .WithExposedHeaders(CorrelationIdMiddleware.Cabecalho)));

    var app = builder.Build();

    app.UseMotelLogs();
    app.UseExceptionHandler();
    app.UseStatusCodePages();

    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
        app.UseSwaggerUI(o =>
        {
            o.SwaggerEndpoint("/openapi/v1.json", "Motel API v1");
            o.DocumentTitle = "Motel API";
            o.EnablePersistAuthorization();
        });
    }
    else
    {
        app.UseHsts();
    }

    app.UseHttpsRedirection();
    app.UseCors();
    app.UseRateLimiter();
    app.UseAuthentication();
    app.UseAuthorization();

    app.MapControllers();
    app.MapHealthChecks("/health").AllowAnonymous();

    await app.RunAsync();
}
catch (Exception ex) when (ex is not HostAbortedException)
{
    Log.Fatal(ex, "A aplicação terminou de forma inesperada");
    throw;
}
finally
{
    await Log.CloseAndFlushAsync();
}

public partial class Program
{
    public const string PoliticaLimiteLogin = "login";
}
