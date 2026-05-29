using ChecadorStil.WinForms.Models;

namespace ChecadorStil.WinForms.Services;

internal sealed class FingerprintTemplateCache
{
    private readonly List<EmpleadoHuellaDto> _templates = [];

    public IReadOnlyList<EmpleadoHuellaDto> Templates => _templates;
    public int Count => _templates.Count;
    public DateTime? LastSyncAt { get; private set; }

    public void Replace(IEnumerable<EmpleadoHuellaDto> templates)
    {
        _templates.Clear();
        _templates.AddRange(templates.Where(template =>
            template.NoReloj > 0 &&
            !string.IsNullOrWhiteSpace(template.Nombre) &&
            !string.IsNullOrWhiteSpace(template.Huella)));
        LastSyncAt = DateTime.Now;
    }

    public void Upsert(EmpleadoHuellaDto template)
    {
        if (template.NoReloj <= 0 || string.IsNullOrWhiteSpace(template.Huella))
        {
            return;
        }

        int index = _templates.FindIndex(current => current.NoReloj == template.NoReloj);
        if (index >= 0)
        {
            _templates[index] = template;
        }
        else
        {
            _templates.Add(template);
        }

        LastSyncAt = DateTime.Now;
    }
}
