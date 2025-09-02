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
        var cs = config.GetConnectionString("Oracle")
                 ?? throw new InvalidOperationException("Connection string 'Oracle' não encontrada.");

        services.AddDbContext<AppDbContext>(opt =>
        {
            opt.UseOracle(cs);
        });
        
        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        services.AddScoped<IMotoRepository, MotoRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        
        services.AddScoped<UsuarioService>();
        services.AddScoped<MotoService>();

        return services;
    }
}