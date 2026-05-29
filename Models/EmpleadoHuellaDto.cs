using System.Text.Json.Serialization;

namespace ChecadorStil.WinForms.Models;

internal sealed class EmpleadoHuellaDto
{
    [JsonPropertyName("noreloj")]
    public int NoReloj { get; set; }

    [JsonPropertyName("nombre")]
    public string Nombre { get; set; } = string.Empty;

    [JsonPropertyName("huella")]
    public string Huella { get; set; } = string.Empty;
}
