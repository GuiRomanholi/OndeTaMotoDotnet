using Microsoft.EntityFrameworkCore;
using OndeTaMotoDotnet.Application.Motos;
using OndeTaMotoDotnet.Application.Users;
using OndeTaMotoDotnet.Domain.Repositories;
using OndeTaMotoDotnet.Infrastructure.Persistence;
using OndeTaMotoDotnet.Infrastructure.Repositories;

namespace OndeTaMotoDotnet.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        // Connection string: appsettings.json -> "ConnectionStrings": { "Oracle": "..." }
        var cs = config.GetConnectionString("Oracle")
                 ?? throw new InvalidOperationException("Connection string 'Oracle' não encontrada.");

        services.AddDbContext<AppDbContext>(opt =>
        {
            // Oracle EF Core provider
            opt.UseOracle(cs);
        });

        // Repositórios
        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        services.AddScoped<IMotoRepository, MotoRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Services de caso de uso
        services.AddScoped<UsuarioService>();
        services.AddScoped<MotoService>();

        return services;
    }
}