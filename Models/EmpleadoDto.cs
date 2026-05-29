using System.Text.Json.Serialization;

namespace ChecadorStil.WinForms.Models;

internal sealed class EmpleadoDto
{
    [JsonPropertyName("noreloj")]
    public int NoReloj { get; set; }

    [JsonPropertyName("nombre")]
    public string Nombre { get; set; } = string.Empty;
}
