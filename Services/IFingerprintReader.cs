namespace ChecadorStil.WinForms.Services;

internal interface IFingerprintReader
{
    string Name { get; }
    bool IsAvailable { get; }
    Task<byte[]> CaptureAsync(CancellationToken cancellationToken = default);
}
