using System.Security.Cryptography;

namespace ChecadorStil.WinForms.Services;

internal sealed class MockFingerprintReader : IFingerprintReader
{
    public string Name => "Lector simulado";
    public bool IsAvailable => true;

    public async Task<byte[]> CaptureAsync(CancellationToken cancellationToken = default)
    {
        await Task.Delay(1200, cancellationToken);

        byte[] templateBytes = new byte[512];
        RandomNumberGenerator.Fill(templateBytes);
        return templateBytes;
    }
}
