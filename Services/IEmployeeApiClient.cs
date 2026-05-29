using ChecadorStil.WinForms.Models;

namespace ChecadorStil.WinForms.Services;

internal interface IEmployeeApiClient
{
    Task<ApiResult<EmpleadoDto>> BuscarEmpleadoAsync(int noReloj, CancellationToken cancellationToken = default);
    Task<ApiResult<IReadOnlyList<EmpleadoHuellaDto>>> ObtenerHuellasAsync(CancellationToken cancellationToken = default);
    Task<ApiResult> RegistrarHuellaAsync(int noReloj, string huellaBase64, CancellationToken cancellationToken = default);
    Task<ApiResult> RegistrarChecadaAsync(int noReloj, string tipoChecada, CancellationToken cancellationToken = default);
}
