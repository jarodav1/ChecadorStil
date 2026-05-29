namespace ChecadorStil.WinForms.Services;

internal static class FingerprintServicesFactory
{
    public static IFingerprintReader CreateReader()
    {
#if USE_DIGITALPERSONA
        if (AppSettings.UseRealFingerprintReader)
        {
            return new DigitalPersonaFingerprintReader();
        }
#endif

        return new MockFingerprintReader();
    }

    public static IFingerprintMatcher CreateMatcher()
    {
#if USE_DIGITALPERSONA
        if (AppSettings.UseRealFingerprintReader)
        {
            return new DigitalPersonaFingerprintMatcher();
        }
#endif

        return new MockFingerprintMatcher();
    }
}
