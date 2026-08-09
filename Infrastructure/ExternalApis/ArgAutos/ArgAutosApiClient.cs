// Infrastructure/ExternalApis/ArgAutos/ArgAutosApiClient.cs
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Domain.Dtos.ArgAutos;
using Domain.Interfaces.Interface_ArgAutos;

namespace Infrastructure.ExternalApis.ArgAutos
{
    public class ArgAutosApiClient : IArgAutosApiClient
    {
        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

        // Sin API key, argautos.com permite solo 3 requests por minuto (RPM) por IP.
        // 20s sería el mínimo matemático (60/3); dejamos 21s de margen.
        private static readonly TimeSpan MinIntervaloEntreRequests = TimeSpan.FromSeconds(21);
        private static readonly SemaphoreSlim Semaforo = new(1, 1);
        private static DateTime _ultimaLlamadaUtc = DateTime.MinValue;

        private readonly HttpClient _httpClient;

        public ArgAutosApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IEnumerable<MarcaExterna>> GetMarcasAsync()
        {
            var items = await ObtenerTodasLasPaginasAsync("brands");
            return items.Select(i => new MarcaExterna(i.Id.ToString(), i.Name));
        }

        public async Task<IEnumerable<ModeloExterna>> GetModelosAsync(string marcaExternalId)
        {
            var items = await ObtenerTodasLasPaginasAsync($"brands/{marcaExternalId}/models");
            return items.Select(i => new ModeloExterna(i.Id.ToString(), i.Name));
        }

        private async Task<List<ArgAutosItem>> ObtenerTodasLasPaginasAsync(string urlInicial)
        {
            var resultado = new List<ArgAutosItem>();
            string? url = urlInicial;

            while (url is not null)
            {
                using var response = await ObtenerConReintentoAsync(url);
                var contenido = await response.Content.ReadFromJsonAsync<ArgAutosListResponse>(JsonOptions);

                if (contenido?.Data is not null)
                    resultado.AddRange(contenido.Data);

                url = contenido?.Links?.Next;
            }

            return resultado;
        }

        // Infrastructure/ExternalApis/ArgAutos/ArgAutosApiClient.cs
        private async Task<HttpResponseMessage> ObtenerConReintentoAsync(string url, int intentosMaximos = 5)
        {
            for (var intento = 1; intento <= intentosMaximos; intento++)
            {
                await EsperarTurnoAsync();

                var response = await _httpClient.GetAsync(url);

                if (response.StatusCode != HttpStatusCode.TooManyRequests)
                {
                    response.EnsureSuccessStatusCode();
                    return response;
                }

                // Backoff creciente: 25s, 40s, 55s, 70s... en vez de siempre 21s.
                // Le da margen extra al servidor para "resetear" su ventana de rate-limit.
                var espera = response.Headers.RetryAfter?.Delta
                    ?? TimeSpan.FromSeconds(25 + (intento * 15));

                await Task.Delay(espera);
            }

            throw new HttpRequestException($"La API externa devolvió 429 tras {intentosMaximos} intentos.");
        }

        // Garantiza que nunca pasen menos de 21s entre dos llamadas reales a la API,
        // sin importar desde dónde se invoque el cliente.
        private async Task EsperarTurnoAsync()
        {
            await Semaforo.WaitAsync();
            try
            {
                var transcurrido = DateTime.UtcNow - _ultimaLlamadaUtc;
                var faltante = MinIntervaloEntreRequests - transcurrido;

                if (faltante > TimeSpan.Zero)
                    await Task.Delay(faltante);

                _ultimaLlamadaUtc = DateTime.UtcNow;
            }
            finally
            {
                Semaforo.Release();
            }
        }
    }
}