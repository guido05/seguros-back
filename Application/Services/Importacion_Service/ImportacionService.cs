using Application.Dtos.Generic;
using Application.Dtos.Importacion;
using Application.Services.Interfaces.IImportacion_Service;
using Domain.Dtos.ArgAutos;
using Domain.Entities.Marca;
using Domain.Entities.Modelo;
using Domain.Entities.Referencia_externa;
using Domain.Interfaces.Interface_ArgAutos;
using Domain.Interfaces.Interface_Marca;
using Domain.Interfaces.Interface_Modelo;
using Domain.Interfaces.Interface_Referencia_Externa;
using System.Net.Http.Json;

namespace Application.Services.Importacion_Service
{
    public class ImportacionService : IImportacionService
    {
        private const string Origen = "ArgAutosApi";

        private readonly IArgAutosApiClient _argAutosApiClient;
        private readonly IMarcaRepository _marcaRepository;
        private readonly IModeloRepository _modeloRepository;
        private readonly IReferenciaExternaRepository _referenciaExternaRepository;

        public ImportacionService(
            IArgAutosApiClient argAutosApiClient,
            IMarcaRepository marcaRepository,
            IModeloRepository modeloRepository,
            IReferenciaExternaRepository referenciaExternaRepository)
        {
            _argAutosApiClient = argAutosApiClient;
            _marcaRepository = marcaRepository;
            _modeloRepository = modeloRepository;
            _referenciaExternaRepository = referenciaExternaRepository;
        }

        public async Task<ApiResponse<ImportacionResultadoDto>> ImportarMarcasYModelosAsync()
        {
            var resultado = new ImportacionResultadoDto();
            var marcasExternas = await _argAutosApiClient.GetMarcasAsync();

            foreach (var marcaExterna in marcasExternas)
            {
                var marcaId = await ObtenerOCrearMarcaAsync(marcaExterna, resultado);
                var modelosExternos = await _argAutosApiClient.GetModelosAsync(marcaExterna.ExternalId);

                foreach (var modeloExterno in modelosExternos)
                    await ObtenerOCrearModeloAsync(modeloExterno, marcaId, resultado);
            }

            return ApiResponse<ImportacionResultadoDto>.Ok(resultado, "Importación finalizada");
        }

        private async Task<int> ObtenerOCrearMarcaAsync(MarcaExterna marcaExterna, ImportacionResultadoDto resultado)
        {
            var referencia = await _referenciaExternaRepository.BuscarAsync(Origen, "Marca", marcaExterna.ExternalId);
            if (referencia is not null)
            {
                resultado.MarcasExistentes++;
                return referencia.EntidadId;
            }

            var marca = new MarcaEntity { Nombre = marcaExterna.Nombre };
            await _marcaRepository.AddAsync(marca);
            await _marcaRepository.SaveChangesAsync();

            await _referenciaExternaRepository.AddAsync(new ReferenciaExterna
            {
                Origen = Origen,
                TipoEntidad = "Marca",
                EntidadId = marca.Id,
                ExternalId = marcaExterna.ExternalId
            });
            await _referenciaExternaRepository.SaveChangesAsync();

            resultado.MarcasCreadas++;
            return marca.Id;
        }

        private async Task ObtenerOCrearModeloAsync(ModeloExterna modeloExterna, int marcaId, ImportacionResultadoDto resultado)
        {
            var referencia = await _referenciaExternaRepository.BuscarAsync(Origen, "Modelo", modeloExterna.ExternalId);
            if (referencia is not null)
            {
                resultado.ModelosExistentes++;
                return;
            }

            var modelo = new ModeloEntity { MarcaId = marcaId, Nombre = modeloExterna.Nombre };
            await _modeloRepository.AddAsync(modelo);
            await _modeloRepository.SaveChangesAsync();

            await _referenciaExternaRepository.AddAsync(new ReferenciaExterna
            {
                Origen = Origen,
                TipoEntidad = "Modelo",
                EntidadId = modelo.Id,
                ExternalId = modeloExterna.ExternalId
            });
            await _referenciaExternaRepository.SaveChangesAsync();

            resultado.ModelosCreados++;
        }
    }
}