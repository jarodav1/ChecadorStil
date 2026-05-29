using ChecadorStil.WinForms.Models;

namespace ChecadorStil.WinForms.Services;

internal interface IFingerprintMatcher
{
    EmpleadoHuellaDto? FindMatch(byte[] capturedTemplate, IEnumerable<EmpleadoHuellaDto> registeredTemplates);
}
