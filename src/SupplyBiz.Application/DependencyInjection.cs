using Microsoft.Extensions.DependencyInjection;
using SupplyBiz.Application.Interfaces;
using SupplyBiz.Application.Services;
using SupplyBiz.Domain.Factories;

namespace SupplyBiz.Application;

/// <summary>
/// Extensão para registro de serviços da camada Application no container de DI.
/// 
/// Princípio SOLID aplicado: DIP (Dependency Inversion)
/// - Centraliza o registro de dependências, facilitando a inversão de controle.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IEmpresaService, EmpresaService>();
        services.AddScoped<IProdutoService, ProdutoService>();
        services.AddScoped<ICotacaoService, CotacaoService>();
        services.AddScoped<IPropostaService, PropostaService>();

        services.AddScoped<ICotacaoFactory, CotacaoFactory>();
        services.AddScoped<IPropostaFactory, PropostaFactory>();

        return services;
    }
}
