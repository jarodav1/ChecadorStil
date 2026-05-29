using ChecadorStil.WinForms.Models;
using ChecadorStil.WinForms.Services;
using ChecadorStil.WinForms.Ui;

namespace ChecadorStil.WinForms;

internal sealed class ClockPunchForm : Form
{
    private readonly IEmployeeApiClient _apiClient;
    private readonly IFingerprintReader _fingerprintReader;
    private readonly IFingerprintMatcher _fingerprintMatcher;
    private readonly FingerprintTemplateCache _fingerprintTemplateCache;
    private readonly RadioButton _entradaRadioButton;
    private readonly RadioButton _salidaRadioButton;
    private readonly Button _captureButton;
    private readonly Label _messageLabel;

    public ClockPunchForm(
        IEmployeeApiClient apiClient,
        IFingerprintReader fingerprintReader,
        IFingerprintMatcher fingerprintMatcher,
        FingerprintTemplateCache fingerprintTemplateCache)
    {
        _apiClient = apiClient;
        _fingerprintReader = fingerprintReader;
        _fingerprintMatcher = fingerprintMatcher;
        _fingerprintTemplateCache = fingerprintTemplateCache;

        Text = "Registrar checada";
        MinimumSize = new Size(720, 500);
        ClientSize = new Size(740, 520);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Theme.Background;
        Font = Theme.BodyFont;

        TableLayoutPanel root = new()
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(34),
            RowCount = 4,
            ColumnCount = 1
        };
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        _entradaRadioButton = new RadioButton
        {
            Text = "Entrada",
            Checked = true,
            AutoSize = true,
            Font = Theme.HeaderFont,
            ForeColor = Theme.Text,
            Margin = new Padding(0)
        };

        _salidaRadioButton = new RadioButton
        {
            Text = "Salida",
            AutoSize = true,
            Font = Theme.HeaderFont,
            ForeColor = Theme.Text,
            Margin = new Padding(24, 0, 0, 0)
        };

        FlowLayoutPanel typeRow = new()
        {
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Margin = new Padding(0, 10, 0, 28)
        };
        typeRow.Controls.Add(_entradaRadioButton);
        typeRow.Controls.Add(_salidaRadioButton);

        _captureButton = Theme.PrimaryButton("Leer huella y registrar");
        _captureButton.Width = 230;
        _captureButton.Click += async (_, _) => await CaptureAndRegisterAsync();

        _messageLabel = Theme.Label("", Theme.HeaderFont, Theme.MutedText);
        _messageLabel.AutoSize = false;
        _messageLabel.Dock = DockStyle.Fill;
        _messageLabel.Padding = new Padding(0, 18, 0, 0);

        Label title = Theme.Label("Registrar checada", Theme.TitleFont);
        title.Margin = new Padding(0, 0, 0, 6);
        Label subtitle = Theme.Label("Selecciona el movimiento y coloca el dedo en el lector.", Theme.BodyFont, Theme.MutedText);
        subtitle.Margin = new Padding(0, 0, 0, 26);

        RoundedPanel card = Theme.Card();
        card.Dock = DockStyle.Fill;

        TableLayoutPanel cardLayout = new()
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5
        };
        cardLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        cardLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        cardLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        cardLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        cardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        Label movementLabel = Theme.Label("Tipo de movimiento", Theme.SubHeaderFont);
        movementLabel.Margin = new Padding(0, 0, 0, 4);
        Label readerLabel = Theme.Label($"Lector: {_fingerprintReader.Name}", Theme.BodyFont, Theme.MutedText);
        readerLabel.Margin = new Padding(0, 0, 0, 20);

        cardLayout.Controls.Add(movementLabel, 0, 0);
        cardLayout.Controls.Add(typeRow, 0, 1);
        cardLayout.Controls.Add(readerLabel, 0, 2);
        cardLayout.Controls.Add(_captureButton, 0, 3);
        cardLayout.Controls.Add(_messageLabel, 0, 4);
        card.Controls.Add(cardLayout);

        root.Controls.Add(title, 0, 0);
        root.Controls.Add(subtitle, 0, 1);
        root.Controls.Add(card, 0, 2);

        Controls.Add(root);
    }

    private async Task CaptureAndRegisterAsync()
    {
        string tipoChecada = _entradaRadioButton.Checked ? "Entrada" : "Salida";
        SetBusy(true, "Coloca el dedo en el lector...");

        byte[] fingerprintBytes;
        try
        {
            fingerprintBytes = await _fingerprintReader.CaptureAsync();
        }
        catch (Exception ex)
        {
            SetBusy(false);
            SetMessage($"No se pudo capturar la huella: {ex.Message}", false);
            return;
        }

        SetMessage("Huella capturada. Comparando localmente...", true);
        EmpleadoHuellaDto? employee = _fingerprintMatcher.FindMatch(fingerprintBytes, _fingerprintTemplateCache.Templates);
        if (employee is null)
        {
            SetBusy(false);
            SetMessage("Huella no reconocida.", false);
            return;
        }

        SetMessage($"Empleado identificado: {employee.NoReloj} - {employee.Nombre}. Registrando {tipoChecada}...", true);

        ApiResult result = await _apiClient.RegistrarChecadaAsync(employee.NoReloj, tipoChecada);
        SetBusy(false);

        if (result.Success)
        {
            SetMessage($"Registro de {tipoChecada} correcto.", true);
            return;
        }

        SetMessage(result.Message, false);
    }

    private void SetBusy(bool busy, string? message = null)
    {
        _captureButton.Enabled = !busy;
        _entradaRadioButton.Enabled = !busy;
        _salidaRadioButton.Enabled = !busy;

        if (!string.IsNullOrWhiteSpace(message))
        {
            SetMessage(message, true);
        }
    }

    private void SetMessage(string message, bool success)
    {
        _messageLabel.Text = message;
        _messageLabel.ForeColor = success ? Theme.Success : Theme.Error;
    }
}
