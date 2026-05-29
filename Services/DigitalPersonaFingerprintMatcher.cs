#if USE_DIGITALPERSONA
using System.Text;
using ChecadorStil.WinForms.Models;
using DPUruNet;

namespace ChecadorStil.WinForms.Services;

internal sealed class DigitalPersonaFingerprintMatcher : IFingerprintMatcher
{
    private const int TargetFalseAcceptRate = 21474;

    public EmpleadoHuellaDto? FindMatch(byte[] capturedTemplate, IEnumerable<EmpleadoHuellaDto> registeredTemplates)
    {
        Fmd capturedFmd = DeserializeBase64Template(Convert.ToBase64String(capturedTemplate));

        foreach (EmpleadoHuellaDto registeredTemplate in registeredTemplates)
        {
            Fmd registeredFmd;
            try
            {
                registeredFmd = DeserializeBase64Template(registeredTemplate.Huella);
            }
            catch
            {
                continue;
            }

            CompareResult compareResult = Comparison.Compare(capturedFmd, 0, registeredFmd, 0);
            if (compareResult.ResultCode == Constants.ResultCode.DP_SUCCESS &&
                compareResult.Score < TargetFalseAcceptRate)
            {
                return registeredTemplate;
            }
        }

        return null;
    }

    private static Fmd DeserializeBase64Template(string templateBase64)
    {
        byte[] bytes = Convert.FromBase64String(templateBase64);
        string xml = Encoding.UTF8.GetString(bytes);
        return Fmd.DeserializeXml(xml);
    }
}
#endif
