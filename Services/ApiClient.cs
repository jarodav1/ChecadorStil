using System.Net.Http.Json;
using System.Text.Json;
using ChecadorStil.WinForms.Models;

namespace ChecadorStil.WinForms.Services;

internal sealed class ApiClient : IEmployeeApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _httpClient;

    public ApiClient()
    {
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(AppSettings.ApiBaseUrl)
        };

        if (!string.IsNullOrWhiteSpace(AppSettings.ApiKey))
        {
            _httpClient.DefaultRequestHeaders.Add(AppSettings.ApiKeyHeaderName, AppSettings.ApiKey);
        }
    }

    public async Task<ApiResult<EmpleadoDto>> BuscarEmpleadoAsync(int noReloj, CancellationToken cancellationToken = default)
    {
        try
        {
            using HttpResponseMessage response = await _httpClient.GetAsync($"/api/Empleado/{noReloj}", cancellationToken);
            string body = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                return ApiResult<EmpleadoDto>.Fail(ExtractMessage(body));
            }

            EmpleadoDto? empleado = JsonSerializer.Deserialize<EmpleadoDto>(body, JsonOptions);
            if (empleado is null || empleado.NoReloj <= 0 || string.IsNullOrWhiteSpace(empleado.Nombre))
            {
                return ApiResult<EmpleadoDto>.Fail("El servicio regreso una respuesta incompleta.");
            }

            return ApiResult<EmpleadoDto>.Ok(empleado);
        }
        catch (Exception ex)
        {
            return ApiResult<EmpleadoDto>.Fail($"No se pudo consultar el empleado: {ex.Message}");
        }
    }

    public async Task<ApiResult<IReadOnlyList<EmpleadoHuellaDto>>> ObtenerHuellasAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            using HttpResponseMessage response = await _httpClient.GetAsync("/api/Empleado/huellas", cancellationToken);
            string body = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                return ApiResult<IReadOnlyList<EmpleadoHuellaDto>>.Fail(ExtractMessage(body));
            }

            List<EmpleadoHuellaDto>? huellas = JsonSerializer.Deserialize<List<EmpleadoHuellaDto>>(body, JsonOptions);
            if (huellas is null)
            {
                return ApiResult<IReadOnlyList<EmpleadoHuellaDto>>.Fail("El servicio no regreso huellas validas.");
            }

            return ApiResult<IReadOnlyList<EmpleadoHuellaDto>>.Ok(huellas);
        }
        catch (Exception ex)
        {
            return ApiResult<IReadOnlyList<EmpleadoHuellaDto>>.Fail($"No se pudieron descargar las huellas: {ex.Message}");
        }
    }

    public async Task<ApiResult> RegistrarHuellaAsync(int noReloj, string huellaBase64, CancellationToken cancellationToken = default)
    {
        var payload = new
        {
            noreloj = noReloj,
            huella = huellaBase64,
        };

        return await PostAsync("/api/Empleado", payload, cancellationToken);
    }

    public async Task<ApiResult> RegistrarChecadaAsync(int noReloj, string tipoChecada, CancellationToken cancellationToken = default)
    {
        var payload = new
        {
            noreloj = noReloj,
            EntraSale = tipoChecada,
            equipo = AppSettings.Equipo,
        };

        return await PostAsync("/api/Empleado/Verificar", payload, cancellationToken);
    }

    private async Task<ApiResult> PostAsync(string url, object payload, CancellationToken cancellationToken)
    {
        try
        {
            using HttpResponseMessage response = await _httpClient.PostAsJsonAsync(url, payload, JsonOptions, cancellationToken);
            string body = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                return ApiResult.Fail(ExtractMessage(body));
            }

            return ApiResult.Ok(ExtractMessage(body, "Registro correcto."));
        }
        catch (Exception ex)
        {
            return ApiResult.Fail($"No se pudo completar la solicitud: {ex.Message}");
        }
    }

    private static string ExtractMessage(string body, string fallback = "Operacion correcta.")
    {
        if (string.IsNullOrWhiteSpace(body))
        {
            return fallback;
        }

        try
        {
            using JsonDocument document = JsonDocument.Parse(body);
            JsonElement root = document.RootElement;

            if (root.ValueKind == JsonValueKind.String)
            {
                return root.GetString() ?? fallback;
            }

            foreach (string name in new[] { "message", "mensaje", "error", "title", "detail" })
            {
                if (root.TryGetProperty(name, out JsonElement property) && property.ValueKind == JsonValueKind.String)
                {
                    return property.GetString() ?? fallback;
                }
            }
        }
        catch (JsonException)
        {
            return body.Trim();
        }

        return body.Trim();
    }
}
