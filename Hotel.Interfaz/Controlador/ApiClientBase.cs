using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;
using System.Text.Json;
using Hotel.Utilitario;

namespace Hotel.Interfaz.Controlador
{
    public abstract class ApiClientBase
    {
        protected readonly HttpClient _httpClient;
        protected readonly JsonSerializerOptions _jsonOptions;
        protected readonly string _urlBase;

        protected ApiClientBase(IConfiguration configuration)
        {
            string? urlBase = configuration["ApiSettings:UrlBase"];
            if (string.IsNullOrWhiteSpace(urlBase))
                throw new InvalidOperationException("No se encontró ApiSettings:UrlBase en appsetting.json.");

            if (!urlBase.EndsWith("/"))
                urlBase += "/";

            _urlBase = urlBase;

            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (req, cert, chain, errors) =>
                    errors == System.Net.Security.SslPolicyErrors.None ||
                    (req.RequestUri?.IsLoopback ?? false)
            };

            _httpClient = new HttpClient(handler)
            {
                Timeout = TimeSpan.FromSeconds(25)
            };

            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
        }

        protected async Task<Result<T>> GetAsync<T>(string rutaRelativa)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_urlBase}{rutaRelativa}");
                return await DeserializarResultadoAsync<T>(response);
            }
            catch (Exception ex)
            {
                return Result<T>.Fail($"No se pudo conectar con la API ({rutaRelativa}): {ex.Message}");
            }
        }

        protected async Task<Result<T>> PostAsync<T>(string rutaRelativa, object? cuerpo = null)
        {
            try
            {
                HttpResponseMessage response = cuerpo == null
                    ? await _httpClient.PostAsync($"{_urlBase}{rutaRelativa}", null)
                    : await _httpClient.PostAsJsonAsync($"{_urlBase}{rutaRelativa}", cuerpo);
                return await DeserializarResultadoAsync<T>(response);
            }
            catch (Exception ex)
            {
                return Result<T>.Fail($"Error al enviar datos ({rutaRelativa}): {ex.Message}");
            }
        }

        protected async Task<Result<T>> PutAsync<T>(string rutaRelativa, object? cuerpo = null)
        {
            try
            {
                HttpResponseMessage response = cuerpo == null
                    ? await _httpClient.PutAsync($"{_urlBase}{rutaRelativa}", null)
                    : await _httpClient.PutAsJsonAsync($"{_urlBase}{rutaRelativa}", cuerpo);
                return await DeserializarResultadoAsync<T>(response);
            }
            catch (Exception ex)
            {
                return Result<T>.Fail($"Error al actualizar datos ({rutaRelativa}): {ex.Message}");
            }
        }

        protected async Task<Result<T>> DeleteAsync<T>(string rutaRelativa)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"{_urlBase}{rutaRelativa}");
                return await DeserializarResultadoAsync<T>(response);
            }
            catch (Exception ex)
            {
                return Result<T>.Fail($"Error al eliminar datos ({rutaRelativa}): {ex.Message}");
            }
        }

        private async Task<Result<T>> DeserializarResultadoAsync<T>(HttpResponseMessage response)
        {
            var contenido = await response.Content.ReadAsStringAsync();
            if (string.IsNullOrWhiteSpace(contenido))
            {
                return response.IsSuccessStatusCode
                    ? Result<T>.Ok(default!)
                    : Result<T>.Fail($"Respuesta vacía del servidor (HTTP {(int)response.StatusCode}).");
            }

            try
            {
                var res = JsonSerializer.Deserialize<Result<T>>(contenido, _jsonOptions);
                if (res != null)
                {
                    if (!response.IsSuccessStatusCode && res.Success && string.IsNullOrWhiteSpace(res.Error))
                    {
                        res.Success = false;
                        res.Error = $"Error HTTP {(int)response.StatusCode}.";
                    }
                    return res;
                }
            }
            catch
            {
                // Si el backend devolvió un ProblemDetails o texto plano
            }

            return Result<T>.Fail($"Error HTTP {(int)response.StatusCode}: {contenido}");
        }
    }
}
