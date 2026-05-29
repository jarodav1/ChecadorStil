namespace ChecadorStil.WinForms;

internal static class AppSettings
{
    public static readonly bool UseMockApi = false;
    public static readonly bool UseRealFingerprintReader = true;
    public static readonly string Equipo = Environment.MachineName;
    public const string AdminPassword = "Stil.2026##";
    public const string ApiBaseUrl = "https://stiltransportes.dyndns.org:91";
    public const string ApiKeyHeaderName = "apikey";
    public static readonly string ApiKey =
        Environment.GetEnvironmentVariable("CHECADORSTIL_APIKEY") ?? string.Empty;

}
