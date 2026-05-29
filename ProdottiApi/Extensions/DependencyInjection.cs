

using ProdottiApi.Services;

namespace ProdottiApi.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddBusinessServices(this IServiceCollection services)
    {
        // Registra qui tutti i tuoi servizi di business
        services.AddSingleton<IProdottoService, ProdottoService>();
        services.AddTransient<ICategoriaService, CategoriaService>();

        return services;
    }
}
