using Microsoft.Extensions.DependencyInjection;
using Motel.Application.Autenticacao;
using Motel.Application.Caixa;
using Motel.Application.Cadastros;
using Motel.Application.OrdensServico;
using Motel.Application.Suites;
using Motel.Core.Pricing;

namespace Motel.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddMotelApplication(this IServiceCollection services)
    {
        services.AddSingleton<ICalculadoraPermanencia, CalculadoraPermanencia>();
        services.AddSingleton(TimeProvider.System);

        services.AddScoped<IAutenticacaoService, AutenticacaoService>();
        services.AddScoped<ICategoriaService, CategoriaService>();
        services.AddScoped<IProdutoService, ProdutoService>();
        services.AddScoped<IValorUsoService, ValorUsoService>();
        services.AddScoped<ISuiteConsultaService, SuiteConsultaService>();
        services.AddScoped<ICheckInService, CheckInService>();
        services.AddScoped<ISuiteOperacaoService, SuiteOperacaoService>();
        services.AddScoped<IOrdemServicoConsultaService, OrdemServicoConsultaService>();
        services.AddScoped<IConsumoService, ConsumoService>();
        services.AddScoped<IPagamentoService, PagamentoService>();
        services.AddScoped<ICaixaService, CaixaService>();
        return services;
    }
}
