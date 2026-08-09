using Domain.Interfaces.Interface_ArgAutos;
using Domain.Interfaces.Interface_Aseguradora;
using Domain.Interfaces.Interface_Cliente;
using Domain.Interfaces.Interface_Cuota_Poliza;
using Domain.Interfaces.Interface_Estado_Cuota;
using Domain.Interfaces.Interface_Estado_Poliza;
using Domain.Interfaces.Interface_Estado_Siniestro;
using Domain.Interfaces.Interface_Marca;
using Domain.Interfaces.Interface_Modelo;
using Domain.Interfaces.Interface_Poliza;
using Domain.Interfaces.Interface_Referencia_Externa;
using Domain.Interfaces.Interface_Siniestro;
using Domain.Interfaces.Interface_Tipo_Cobertura;
using Domain.Interfaces.Interface_Tipo_Poliza;
using Domain.Interfaces.Interface_Tipo_Seguro;
using Domain.Interfaces.Interface_Tipo_Siniestro;
using Domain.Interfaces.Interface_Tipo_Vehiculo;
using Domain.Interfaces.Interface_Vehiculo;
using Infrastructure.Data.Context;
using Infrastructure.ExternalApis.ArgAutos;
using Infrastructure.Repositories.Aseguradora_Repository;
using Infrastructure.Repositories.Cliente_Repository;
using Infrastructure.Repositories.Cuota_Poliza_Repository;
using Infrastructure.Repositories.Estado_Cuota_Repository;
using Infrastructure.Repositories.Estado_Poliza_Repository;
using Infrastructure.Repositories.Estado_Siniestro_Repository;
using Infrastructure.Repositories.Marca_Repository;
using Infrastructure.Repositories.Modelo_Repository;
using Infrastructure.Repositories.Poliza_Repository;
using Infrastructure.Repositories.Referencia_Externa_Repository;
using Infrastructure.Repositories.Siniestro_Repository;
using Infrastructure.Repositories.Tipo_Cobertura_Repository;
using Infrastructure.Repositories.Tipo_Poliza_Repository;
using Infrastructure.Repositories.Tipo_Seguro_Repository;
using Infrastructure.Repositories.Tipo_Siniestro_Repository;
using Infrastructure.Repositories.Tipo_Vehiculo_Repository;
using Infrastructure.Repositories.Vehiculo_Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class DependencyInjection
{
    // Regla: si hay connection string -> Postgres (Npgsql).
    // Si no hay y estamos en Development -> fallback a SQLite local.
    // Si no hay y NO es Development -> excepción clara al arrancar (no crea sqlite en prod).
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        bool isDevelopment)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<AppDbContext>(options =>
        {
            if (!string.IsNullOrWhiteSpace(connectionString))
            {
                options.UseNpgsql(connectionString);
            }
            else if (isDevelopment)
            {
                options.UseSqlite("Data Source=seguros.db");
            }
            else
            {
                throw new InvalidOperationException(
                    "Falta configurar la connection string 'DefaultConnection' " +
                    "(ConnectionStrings__DefaultConnection) para el entorno de producción.");
            }
        });

        services.AddHttpClient<IArgAutosApiClient, ArgAutosApiClient>(client =>
        {
            var baseUrl = configuration["ArgAutosApi:BaseUrl"]
                ?? throw new InvalidOperationException("Falta configurar 'ArgAutosApi:BaseUrl' en appsettings.json");

            client.BaseAddress = new Uri(baseUrl);
        });

        services.AddScoped<IClienteRepository, ClienteRepository>();
        services.AddScoped<IEstadoPolizaRepository, EstadoPolizaRepository>();
        services.AddScoped<ITipoCoberturaRepository, TipoCoberturaRepository>();
        services.AddScoped<ITipoPolizaRepository, TipoPolizaRepository>();
        services.AddScoped<ITipoSeguroRepository, TipoSeguroRepository>();
        services.AddScoped<IReferenciaExternaRepository, ReferenciaExternaRepository>();
        services.AddScoped<IModeloRepository, ModeloRepository>();
        services.AddScoped<IMarcaRepository, MarcaRepository>();
        services.AddScoped<IAseguradoraRepository, AseguradoraRepository>();
        services.AddScoped<IVehiculoRepository, VehiculoRepository>();
        services.AddScoped<IPolizaRepository, PolizaRepository>();
        services.AddScoped<IEstadoCuotaRepository, EstadoCuotaRepository>();
        services.AddScoped<ICuotaPolizaRepository, CuotaPolizaRepository>();
        services.AddScoped<ITipoSiniestroRepository, TipoSiniestroRepository>();
        services.AddScoped<IEstadoSiniestroRepository, EstadoSiniestroRepository>();
        services.AddScoped<ISiniestroRepository, SiniestroRepository>();
        services.AddScoped<ITipoVehiculoRepository, TipoVehiculoRepository>();

        return services;
    }
}