using ChecadorStil.WinForms.Models;
using ChecadorStil.WinForms.Services;
using ChecadorStil.WinForms.Ui;

namespace ChecadorStil.WinForms;

internal sealed class RegisterFingerprintForm : Form
{
    private readonly IEmployeeApiClient _apiClient;
    private readonly IFingerprintReader _fingerprintReader;
    private readonly FingerprintTemplateCache _fingerprintTemplateCache;
    private readonly TextBox _employeeNumberTextBox;
    private readonly Label _employeeLabel;
    private readonly Label _messageLabel;
    private readonly Button _searchButton;
    private readonly Button _captureButton;
    private EmpleadoDto? _employee;

    public RegisterFingerprintForm(IEmployeeApiClient apiClient, IFingerprintReader fingerprintReader, FingerprintTemplateCache fingerprintTemplateCache)
    {
        _apiClient = apiClient;
        _fingerprintReader = fingerprintReader;
        _fingerprintTemplateCache = fingerprintTemplateCache;

        Text = "Registrar huella";
        MinimumSize = new Size(760, 560);
        ClientSize = new Size(780, 580);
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

        _employeeNumberTextBox = Theme.TextBox();
        _employeeNumberTextBox.Dock = DockStyle.Fill;
        _employeeNumberTextBox.Margin = new Padding(0, 6, 0, 0);
        _employeeNumberTextBox.KeyPress += OnlyDigits;

        _searchButton = Theme.PrimaryButton("Buscar");
        _searchButton.Width = 130;
        _searchButton.Click += async (_, _) => await SearchEmployeeAsync();

        TableLayoutPanel searchRow = new()
        {
            AutoSize = false,
            ColumnCount = 3,
            RowCount = 1,
            Dock = DockStyle.Top,
            Height = 48,
            Margin = new Padding(0, 8, 0, 24)
        };
        searchRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 250));
        searchRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 12));
        searchRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140));
        searchRow.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        searchRow.Controls.Add(_employeeNumberTextBox, 0, 0);
        searchRow.Controls.Add(new Panel(), 1, 0);
        searchRow.Controls.Add(_searchButton, 2, 0);

        _employeeLabel = Theme.Label("Empleado no seleccionado", Theme.HeaderFont, Theme.MutedText);
        _employeeLabel.Margin = new Padding(0, 0, 0, 18);

        _captureButton = Theme.PrimaryButton("Capturar y registrar huella");
        _captureButton.Width = 250;
        _captureButton.Enabled = false;
        _captureButton.Click += async (_, _) => await CaptureAndSaveAsync();

        _messageLabel = Theme.Label("", Theme.BodyFont, Theme.MutedText);
        _messageLabel.AutoSize = false;
        _messageLabel.Dock = DockStyle.Fill;
        _messageLabel.Padding = new Padding(0, 14, 0, 0);

        Label title = Theme.Label("Registro de huella", Theme.TitleFont);
        title.Margin = new Padding(0, 0, 0, 6);
        Label subtitle = Theme.Label("Busca el empleado y captura la plantilla biometrica.", Theme.BodyFont, Theme.MutedText);
        subtitle.Margin = new Padding(0, 0, 0, 26);

        RoundedPanel card = Theme.Card();
        card.Dock = DockStyle.Fill;

        TableLayoutPanel cardLayout = new()
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 6
        };
        cardLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        cardLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        cardLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        cardLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        cardLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        cardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        Label employeeNumberLabel = Theme.Label("Numero de empleado", Theme.SubHeaderFont);
        employeeNumberLabel.Margin = new Padding(0, 0, 0, 4);
        Label readerLabel = Theme.Label($"Lector: {_fingerprintReader.Name}", Theme.BodyFont, Theme.MutedText);
        readerLabel.Margin = new Padding(0, 0, 0, 18);

        cardLayout.Controls.Add(employeeNumberLabel, 0, 0);
        cardLayout.Controls.Add(searchRow, 0, 1);
        cardLayout.Controls.Add(_employeeLabel, 0, 2);
        cardLayout.Controls.Add(readerLabel, 0, 3);
        cardLayout.Controls.Add(_captureButton, 0, 4);
        cardLayout.Controls.Add(_messageLabel, 0, 5);
        card.Controls.Add(cardLayout);

        root.Controls.Add(title, 0, 0);
        root.Controls.Add(subtitle, 0, 1);
        root.Controls.Add(card, 0, 2);

        Controls.Add(root);
    }

    private static void OnlyDigits(object? sender, KeyPressEventArgs e)
    {
        if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
        {
            e.Handled = true;
        }
    }

    private async Task SearchEmployeeAsync()
    {
        if (!int.TryParse(_employeeNumberTextBox.Text, out int employeeNumber))
        {
            SetMessage("Captura un numero de empleado valido.", false);
            return;
        }

        SetBusy(true, "Buscando empleado...");
        ApiResult<EmpleadoDto> result = await _apiClient.BuscarEmpleadoAsync(employeeNumber);
        SetBusy(false);

        if (!result.Success || result.Data is null)
        {
            _employee = null;
            _captureButton.Enabled = false;
            _employeeLabel.Text = "Empleado no seleccionado";
            _employeeLabel.ForeColor = Theme.MutedText;
            SetMessage(result.Message, false);
            return;
        }

        _employee = result.Data;
        _employeeLabel.Text = $"{_employee.NoReloj} - {_employee.Nombre}";
        _employeeLabel.ForeColor = Theme.Text;
        _captureButton.Enabled = true;
        SetMessage("Empleado encontrado. Ya puedes capturar la huella.", true);
    }

    private async Task CaptureAndSaveAsync()
    {
        if (_employee is null)
        {
            SetMessage("Primero busca un empleado.", false);
            return;
        }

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

        string base64 = Convert.ToBase64String(fingerprintBytes);
        SetMessage("Huella capturada. Enviando registro...", true);

        ApiResult result = await _apiClient.RegistrarHuellaAsync(_employee.NoReloj, base64);
        SetBusy(false);

        if (result.Success)
        {
            _fingerprintTemplateCache.Upsert(new EmpleadoHuellaDto
            {
                NoReloj = _employee.NoReloj,
                Nombre = _employee.Nombre,
                Huella = base64
            });
        }

        SetMessage(result.Success ? "Huella registrada correctamente." : result.Message, result.Success);
    }

    private void SetBusy(bool busy, string? message = null)
    {
        _searchButton.Enabled = !busy;
        _captureButton.Enabled = !busy && _employee is not null;
        _employeeNumberTextBox.Enabled = !busy;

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
