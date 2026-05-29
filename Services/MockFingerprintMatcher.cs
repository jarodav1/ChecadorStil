using ChecadorStil.WinForms.Models;

namespace ChecadorStil.WinForms.Services;

internal sealed class MockFingerprintMatcher : IFingerprintMatcher
{
    public EmpleadoHuellaDto? FindMatch(byte[] capturedTemplate, IEnumerable<EmpleadoHuellaDto> registeredTemplates)
    {
        return registeredTemplates.FirstOrDefault();
    }
}
