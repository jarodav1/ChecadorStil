#if USE_DIGITALPERSONA
using System.Text;
using DPUruNet;

namespace ChecadorStil.WinForms.Services;

internal sealed class DigitalPersonaFingerprintReader : IFingerprintReader, IDisposable
{
    private Reader? _reader;
    private string? _lastError;

    public string Name => _reader?.Description.Name ?? "DigitalPersona U.are.U 4500";
    public bool IsAvailable => GetReader() is not null;

    public async Task<byte[]> CaptureAsync(CancellationToken cancellationToken = default)
    {
        return await Task.Run(() =>
        {
            try
            {
                Reader reader = OpenReaderForCapture();
                EnsureReaderReady(reader);

                int resolution = reader.Capabilities.Resolutions.Length > 0
                    ? reader.Capabilities.Resolutions[0]
                    : 500;

                CaptureResult captureResult = reader.Capture(
                    Constants.Formats.Fid.ANSI,
                    Constants.CaptureProcessing.DP_IMG_PROC_DEFAULT,
                    5000,
                    resolution);

                cancellationToken.ThrowIfCancellationRequested();

                if (captureResult.ResultCode != Constants.ResultCode.DP_SUCCESS || captureResult.Data is null)
                {
                    throw new InvalidOperationException($"No se pudo capturar la huella. Codigo: {captureResult.ResultCode}");
                }

                DataResult<Fmd> fmdResult = FeatureExtraction.CreateFmdFromFid(captureResult.Data, Constants.Formats.Fmd.ANSI);
                if (fmdResult.ResultCode != Constants.ResultCode.DP_SUCCESS || fmdResult.Data is null)
                {
                    throw new InvalidOperationException($"No se pudo crear la plantilla de huella. Codigo: {fmdResult.ResultCode}");
                }

                string serializedTemplate = Fmd.SerializeXml(fmdResult.Data);
                return Encoding.UTF8.GetBytes(serializedTemplate);
            }
            finally
            {
                Dispose();
            }
        }, cancellationToken);
    }

    public void Dispose()
    {
        if (_reader is null)
        {
            return;
        }

        try
        {
            _reader.Dispose();
        }
        catch
        {
            // The SDK can throw during shutdown if the device was unplugged.
        }

        _reader = null;
    }

    private Reader? GetReader()
    {
        if (_reader is not null)
        {
            return _reader;
        }

        try
        {
            ReaderCollection readers = ReaderCollection.GetReaders();
            _reader = readers.Count > 0 ? readers[0] : null;
            _lastError = _reader is null ? "No se encontro lector DigitalPersona conectado." : null;
            return _reader;
        }
        catch (Exception ex)
        {
            _lastError = $"No se pudo inicializar el SDK DigitalPersona: {ex.Message}";
            return null;
        }
    }

    private Reader OpenReaderForCapture()
    {
        Reader reader = RefreshReader() ?? throw new InvalidOperationException(_lastError ?? "No se encontro lector DigitalPersona conectado.");

        Constants.ResultCode resultCode = TryOpen(reader, Constants.CapturePriority.DP_PRIORITY_COOPERATIVE);
        if (resultCode == Constants.ResultCode.DP_SUCCESS)
        {
            return reader;
        }

        TryReset(reader);
        DisposeReader(reader);

        reader = RefreshReader() ?? throw new InvalidOperationException(_lastError ?? "No se encontro lector DigitalPersona conectado.");
        resultCode = TryOpen(reader, Constants.CapturePriority.DP_PRIORITY_COOPERATIVE);
        if (resultCode == Constants.ResultCode.DP_SUCCESS)
        {
            return reader;
        }

        DisposeReader(reader);
        reader = RefreshReader() ?? throw new InvalidOperationException(_lastError ?? "No se encontro lector DigitalPersona conectado.");
        resultCode = TryOpen(reader, Constants.CapturePriority.DP_PRIORITY_EXCLUSIVE);
        if (resultCode == Constants.ResultCode.DP_SUCCESS)
        {
            return reader;
        }

        throw new InvalidOperationException($"No se pudo abrir el lector DigitalPersona. Codigo: {resultCode}");
    }

    private Reader? RefreshReader()
    {
        Dispose();
        return GetReader();
    }

    private static Constants.ResultCode TryOpen(Reader reader, Constants.CapturePriority priority)
    {
        try
        {
            return reader.Open(priority);
        }
        catch
        {
            return Constants.ResultCode.DP_DEVICE_FAILURE;
        }
    }

    private static void EnsureReaderReady(Reader reader)
    {
        Constants.ResultCode resultCode = reader.GetStatus();
        if (resultCode != Constants.ResultCode.DP_SUCCESS)
        {
            throw new InvalidOperationException($"No se pudo obtener el estado del lector. Codigo: {resultCode}");
        }

        if (reader.Status.Status == Constants.ReaderStatuses.DP_STATUS_BUSY)
        {
            Thread.Sleep(150);
            resultCode = reader.GetStatus();
            if (resultCode != Constants.ResultCode.DP_SUCCESS)
            {
                throw new InvalidOperationException($"No se pudo obtener el estado del lector. Codigo: {resultCode}");
            }
        }

        if (reader.Status.Status == Constants.ReaderStatuses.DP_STATUS_NEED_CALIBRATION)
        {
            Constants.ResultCode calibrationResult = reader.Calibrate();
            if (calibrationResult != Constants.ResultCode.DP_SUCCESS)
            {
                throw new InvalidOperationException($"No se pudo calibrar el lector. Codigo: {calibrationResult}");
            }
        }

        if (reader.Status.Status != Constants.ReaderStatuses.DP_STATUS_READY)
        {
            throw new InvalidOperationException($"El lector no esta listo. Estado: {reader.Status.Status}");
        }
    }

    private static void TryReset(Reader reader)
    {
        try
        {
            reader.Reset();
            Thread.Sleep(350);
        }
        catch
        {
            // Best effort recovery before reacquiring the device.
        }
    }

    private static void DisposeReader(Reader reader)
    {
        try
        {
            reader.Dispose();
        }
        catch
        {
            // The SDK can throw during shutdown if the device was unplugged.
        }
    }
}
#endif
