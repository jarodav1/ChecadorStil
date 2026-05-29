using ChecadorStil.WinForms.Models;

namespace ChecadorStil.WinForms.Services;

internal sealed class MockApiClient : IEmployeeApiClient
{
    private readonly List<EmpleadoDto> _employees =
    [
        new() { NoReloj = 1001, Nombre = "Ana Martinez Lopez" },
        new() { NoReloj = 1002, Nombre = "Carlos Ramirez Soto" },
        new() { NoReloj = 1003, Nombre = "Daniela Torres Vega" }
    ];

    private readonly List<EmpleadoHuellaDto> _fingerprints;

    public MockApiClient()
    {
        _fingerprints =
        [
            new()
            {
                NoReloj = 1001,
                Nombre = "Ana Martinez Lopez",
                Huella = Convert.ToBase64String(CreateTemplate(1001))
            },
            new()
            {
                NoReloj = 1002,
                Nombre = "Carlos Ramirez Soto",
                Huella = Convert.ToBase64String(CreateTemplate(1002))
            }
        ];
    }

    public async Task<ApiResult<EmpleadoDto>> BuscarEmpleadoAsync(int noReloj, CancellationToken cancellationToken = default)
    {
        await SimulateNetworkAsync(cancellationToken);

        EmpleadoDto? employee = _employees.FirstOrDefault(item => item.NoReloj == noReloj);
        return employee is null
            ? ApiResult<EmpleadoDto>.Fail($"No existe empleado con numero {noReloj}.")
            : ApiResult<EmpleadoDto>.Ok(employee);
    }

    public async Task<ApiResult<IReadOnlyList<EmpleadoHuellaDto>>> ObtenerHuellasAsync(CancellationToken cancellationToken = default)
    {
        await SimulateNetworkAsync(cancellationToken);
        return ApiResult<IReadOnlyList<EmpleadoHuellaDto>>.Ok(_fingerprints.ToList());
    }

    public async Task<ApiResult> RegistrarHuellaAsync(int noReloj, string huellaBase64, CancellationToken cancellationToken = default)
    {
        await SimulateNetworkAsync(cancellationToken);

        EmpleadoDto? employee = _employees.FirstOrDefault(item => item.NoReloj == noReloj);
        if (employee is null)
        {
            return ApiResult.Fail($"No existe empleado con numero {noReloj}.");
        }

        int index = _fingerprints.FindIndex(item => item.NoReloj == noReloj);
        EmpleadoHuellaDto fingerprint = new()
        {
            NoReloj = employee.NoReloj,
            Nombre = employee.Nombre,
            Huella = huellaBase64
        };

        if (index >= 0)
        {
            _fingerprints[index] = fingerprint;
        }
        else
        {
            _fingerprints.Add(fingerprint);
        }

        return ApiResult.Ok("Huella registrada en mock.");
    }

    public async Task<ApiResult> RegistrarChecadaAsync(int noReloj, string tipoChecada, CancellationToken cancellationToken = default)
    {
        await SimulateNetworkAsync(cancellationToken);

        EmpleadoDto? employee = _employees.FirstOrDefault(item => item.NoReloj == noReloj);
        if (employee is null)
        {
            return ApiResult.Fail($"No existe empleado con numero {noReloj}.");
        }

        return ApiResult.Ok($"Mock: {tipoChecada} registrada para {employee.Nombre} en {AppSettings.Equipo}.");
    }

    private static async Task SimulateNetworkAsync(CancellationToken cancellationToken)
    {
        await Task.Delay(350, cancellationToken);
    }

    private static byte[] CreateTemplate(int seed)
    {
        Random random = new(seed);
        byte[] template = new byte[512];
        random.NextBytes(template);
        return template;
    }
}
