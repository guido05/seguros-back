using Application.Services.Aseguradora_Service;
using Application.Services.Cliente_Service;
using Application.Services.Cuota_Poliza_Service;
using Application.Services.Estado_Cuota_Service;
using Application.Services.Estado_Poliza_Service;
using Application.Services.Estado_Siniestro_Service;
using Application.Services.Importacion_Service;
using Application.Services.Interfaces.IAseguradora_Service;
using Application.Services.Interfaces.ICliente_Interface;
using Application.Services.Interfaces.ICuota_Poliza_Service;
using Application.Services.Interfaces.IEstado_Cuota;
using Application.Services.Interfaces.IEstado_Poliza;
using Application.Services.Interfaces.IEstado_Siniestro_Service;
using Application.Services.Interfaces.IImportacion_Service;
using Application.Services.Interfaces.IMarca_Service;
using Application.Services.Interfaces.IModelo_Service;
using Application.Services.Interfaces.IPoliza_Service;
using Application.Services.Interfaces.ISiniestro_Service;
using Application.Services.Interfaces.ITipo_Cobertura_Service;
using Application.Services.Interfaces.ITipo_Poliza_Service;
using Application.Services.Interfaces.ITipo_Seguro_Service;
using Application.Services.Interfaces.ITipo_Siniestro_Service;
using Application.Services.Interfaces.ITipo_Vehiculo_Service;
using Application.Services.Interfaces.IVehiculo_Service;
using Application.Services.Marca_Service;
using Application.Services.Modelo_Service;
using Application.Services.Poliza_Service;
using Application.Services.Siniestro_Service;
using Application.Services.Tipo_Cobertura_Service;
using Application.Services.Tipo_Poliza_Service;
using Application.Services.Tipo_Seguro_Service;
using Application.Services.Tipo_Siniestro_Service;
using Application.Services.Tipo_Vehiculo_Service;
using Application.Services.Vehiculo_Service;
using Microsoft.Extensions.DependencyInjection;

namespace Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IClienteService, ClienteService>();
        services.AddScoped<IEstadoPolizaService, EstadoPolizaService>();
        services.AddScoped<ITipoCoberturaService, TipoCoberturaService>();
        services.AddScoped<ITipoPolizaService, TipoPolizaService>();
        services.AddScoped<ITipoSeguroService, TipoSeguroService>();
        services.AddScoped<IModeloService, ModeloService>();
        services.AddScoped<IMarcaService, MarcaService>();
        services.AddScoped<IImportacionService, ImportacionService>();
        services.AddScoped<IAseguradoraService, AseguradoraService>();
        services.AddScoped<IVehiculoService, VehiculoService>();
        services.AddScoped<IPolizaService, PolizaService>();
        services.AddScoped<IEstadoCuotaService, EstadoCuotaService>();
        services.AddScoped<ICuotaPolizaService, CuotaPolizaService>();
        services.AddScoped<ITipoSiniestroService, TipoSiniestroService>();
        services.AddScoped<IEstadoSiniestroService, EstadoSiniestroService>();
        services.AddScoped<ISiniestroService, SiniestroService>();
        services.AddScoped<ITipoVehiculoService, TipoVehiculoService>();

        return services;
    }
}