using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;
using System.Text.Json;
using Hotel.Utilitario;

namespace Hotel.Interfaz.Controlador
{
    /// <summary>
    /// Cliente HTTP base para todos los controladores de la interfaz; gestiona URL base, llamadas REST y deserialización de Result&lt;T&gt;.
    /// </summary>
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

            // Permite certificados de desarrollo únicamente para llamadas locales (loopback)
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
                using var doc = JsonDocument.Parse(contenido);
                var root = doc.RootElement;

                // Detectar si viene en formato Result<T> (propiedades success / error / data)
                bool pareceResult = root.ValueKind == JsonValueKind.Object &&
                    (root.TryGetProperty("success", out _) || root.TryGetProperty("Success", out _) ||
                     root.TryGetProperty("error", out _) || root.TryGetProperty("Error", out _));

                if (pareceResult)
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
                else if (!response.IsSuccessStatusCode && root.ValueKind == JsonValueKind.Object)
                {
                    // Extraer detalle legible de ProblemDetails / ValidationProblemDetails de ASP.NET Core
                    if (root.TryGetProperty("errors", out var errorsEl) && errorsEl.ValueKind == JsonValueKind.Object)
                    {
                        var mensajes = new List<string>();
                        foreach (var prop in errorsEl.EnumerateObject())
                        {
                            if (prop.Value.ValueKind == JsonValueKind.Array)
                            {
                                foreach (var item in prop.Value.EnumerateArray())
                                    mensajes.Add(item.GetString() ?? prop.Name);
                            }
                        }
                        if (mensajes.Count > 0)
                            return Result<T>.Fail(string.Join(" ", mensajes));
                    }

                    if (root.TryGetProperty("detail", out var detailEl) && !string.IsNullOrWhiteSpace(detailEl.GetString()))
                        return Result<T>.Fail(detailEl.GetString()!);

                    if (root.TryGetProperty("title", out var titleEl) && !string.IsNullOrWhiteSpace(titleEl.GetString()))
                        return Result<T>.Fail(titleEl.GetString()!);
                }
            }
            catch
            {
                // Si el backend devolvió texto plano u otro formato
            }

            return Result<T>.Fail($"Error HTTP {(int)response.StatusCode}: {contenido}");
        }
    }
}
