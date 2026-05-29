using ChecadorStil.WinForms.Services;
using ChecadorStil.WinForms.Ui;

namespace ChecadorStil.WinForms;

internal sealed class MainForm : Form
{
    private readonly IEmployeeApiClient _apiClient = AppSettings.UseMockApi ? new MockApiClient() : new ApiClient();
    private readonly IFingerprintReader _fingerprintReader = FingerprintServicesFactory.CreateReader();
    private readonly IFingerprintMatcher _fingerprintMatcher = FingerprintServicesFactory.CreateMatcher();
    private readonly FingerprintTemplateCache _fingerprintTemplateCache = new();
    private readonly Label _statusLabel;
    private readonly Button _clockPunchButton;

    public MainForm()
    {
        Text = "Checador Stil";
        MinimumSize = new Size(960, 620);
        ClientSize = new Size(980, 640);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Theme.Background;
        Font = Theme.BodyFont;

        TableLayoutPanel root = new()
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(42, 34, 42, 30),
            RowCount = 3,
            ColumnCount = 1
        };
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        Label title = Theme.Label("Checador Stil", Theme.TitleFont);
        Label subtitle = Theme.Label("Registro de huellas y checadas de empleados", Theme.BodyFont, Theme.MutedText);

        FlowLayoutPanel header = new()
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            AutoSize = true,
            WrapContents = false,
            Margin = new Padding(0, 0, 0, 0)
        };
        title.Margin = new Padding(0, 0, 0, 6);
        header.Controls.Add(title);
        header.Controls.Add(subtitle);

        TableLayoutPanel actions = new()
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 1,
            Padding = new Padding(0, 28, 0, 22)
        };
        actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        actions.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20));
        actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        actions.Controls.Add(CreateActionPanel(
            "Registrar huella de empleado",
            "Alta o actualizacion de plantilla biometrica.",
            OpenFingerprintRegistration), 0, 0);

        actions.Controls.Add(new Panel { Dock = DockStyle.Fill }, 1, 0);

        Panel clockPunchPanel = CreateActionPanel(
            "Registrar entrada/salida",
            "Captura de movimiento usando el lector de huella.",
            OpenClockPunch,
            out _clockPunchButton);
        actions.Controls.Add(clockPunchPanel, 2, 0);

        RoundedPanel statusPanel = Theme.Card();
        statusPanel.Padding = new Padding(0);
        statusPanel.Height = 44;
        statusPanel.Dock = DockStyle.Fill;
        _statusLabel = Theme.StatusLabel("Sincronizando huellas...");
        statusPanel.Controls.Add(_statusLabel);

        root.Controls.Add(header, 0, 0);
        root.Controls.Add(actions, 0, 1);
        root.Controls.Add(statusPanel, 0, 2);

        Controls.Add(root);

        Shown += async (_, _) => await SyncFingerprintsAsync();
    }

    private static Panel CreateActionPanel(string title, string description, EventHandler clickHandler)
    {
        return CreateActionPanel(title, description, clickHandler, out _);
    }

    private static Panel CreateActionPanel(string title, string description, EventHandler clickHandler, out Button button)
    {
        RoundedPanel card = Theme.Card();
        card.Dock = DockStyle.Fill;
        card.Cursor = Cursors.Hand;
        card.NormalBackColor = Theme.Surface;

        TableLayoutPanel layout = new()
        {
            Dock = DockStyle.Fill,
            RowCount = 3,
            ColumnCount = 1,
            Padding = new Padding(0)
        };
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        Label titleLabel = Theme.Label(title, new Font(Theme.HeaderFont.FontFamily, 19F, FontStyle.Bold), Theme.Text);
        Label descriptionLabel = Theme.Label(description, Theme.BodyFont, Theme.MutedText);
        titleLabel.MaximumSize = new Size(420, 0);
        titleLabel.Margin = new Padding(0, 0, 0, 14);
        descriptionLabel.MaximumSize = new Size(420, 0);
        descriptionLabel.Margin = new Padding(0, 0, 0, 20);

        button = Theme.PrimaryButton(title);
        button.Visible = false;
        button.Enabled = true;
        button.Click += clickHandler;
        titleLabel.Click += clickHandler;
        descriptionLabel.Click += clickHandler;
        layout.Click += clickHandler;
        titleLabel.Cursor = Cursors.Hand;
        descriptionLabel.Cursor = Cursors.Hand;
        layout.Cursor = Cursors.Hand;

        Panel spacer = new()
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            Cursor = Cursors.Hand
        };

        layout.Controls.Add(titleLabel, 0, 0);
        layout.Controls.Add(descriptionLabel, 0, 1);
        layout.Controls.Add(spacer, 0, 2);

        card.Controls.Add(layout);
        WireCardInteraction(card, clickHandler);
        return card;
    }

    private static void WireCardInteraction(RoundedPanel card, EventHandler clickHandler)
    {
        Color normalBack = Theme.Surface;
        Color hoverBack = Color.FromArgb(248, 251, 255);
        Color downBack = Color.FromArgb(232, 241, 252);
        Color normalBorder = Theme.Border;
        Color hoverBorder = Color.FromArgb(120, 172, 226);
        Color downBorder = Theme.Primary;

        void SetState(Color backColor, Color borderColor)
        {
            card.BackColor = backColor;
            card.BorderColor = borderColor;
            card.Invalidate();
        }

        void Attach(Control control)
        {
            control.Cursor = Cursors.Hand;
            control.Click += clickHandler;
            control.MouseEnter += (_, _) => SetState(hoverBack, hoverBorder);
            control.MouseLeave += (_, _) =>
            {
                if (!card.ClientRectangle.Contains(card.PointToClient(Cursor.Position)))
                {
                    SetState(normalBack, normalBorder);
                }
            };
            control.MouseDown += (_, args) =>
            {
                if (args.Button == MouseButtons.Left)
                {
                    SetState(downBack, downBorder);
                }
            };
            control.MouseUp += (_, _) =>
            {
                SetState(card.ClientRectangle.Contains(card.PointToClient(Cursor.Position)) ? hoverBack : normalBack,
                    card.ClientRectangle.Contains(card.PointToClient(Cursor.Position)) ? hoverBorder : normalBorder);
            };

            foreach (Control child in control.Controls)
            {
                Attach(child);
            }
        }

        Attach(card);
    }

    private async Task SyncFingerprintsAsync()
    {
        _clockPunchButton.Enabled = false;
        _statusLabel.ForeColor = Theme.MutedText;
        string readerStatus = _fingerprintReader.IsAvailable ? $"Lector: {_fingerprintReader.Name}." : $"Lector no disponible: {_fingerprintReader.Name}.";
        _statusLabel.Text = $"{ApiModeLabel()} {readerStatus} Descargando huellas...";

        var result = await _apiClient.ObtenerHuellasAsync();
        if (!result.Success || result.Data is null)
        {
            _statusLabel.ForeColor = Theme.Error;
            _statusLabel.Text = result.Message;
            return;
        }

        _fingerprintTemplateCache.Replace(result.Data);
        _clockPunchButton.Enabled = _fingerprintTemplateCache.Count > 0;
        bool readerReady = _fingerprintReader.IsAvailable;
        _clockPunchButton.Enabled = _fingerprintTemplateCache.Count > 0 && readerReady;
        _statusLabel.ForeColor = readerReady ? Theme.Success : Theme.Error;
        _statusLabel.Text = readerReady
            ? $"{ApiModeLabel()} Lector: {_fingerprintReader.Name} listo. Huellas sincronizadas: {_fingerprintTemplateCache.Count}."
            : $"{ApiModeLabel()} Huellas sincronizadas: {_fingerprintTemplateCache.Count}. Lector no disponible.";
    }

    private static string ApiModeLabel()
    {
        return AppSettings.UseMockApi ? "Modo mock." : "API real.";
    }

    private void OpenFingerprintRegistration(object? sender, EventArgs e)
    {
        using AdminPasswordForm passwordForm = new();
        if (passwordForm.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        using RegisterFingerprintForm form = new(_apiClient, _fingerprintReader, _fingerprintTemplateCache);
        form.ShowDialog(this);
        RefreshClockPunchState();
    }

    private void OpenClockPunch(object? sender, EventArgs e)
    {
        using ClockPunchForm form = new(_apiClient, _fingerprintReader, _fingerprintMatcher, _fingerprintTemplateCache);
        form.ShowDialog(this);
        RefreshClockPunchState();
    }

    private void RefreshClockPunchState()
    {
        bool readerReady = _fingerprintReader.IsAvailable;
        bool hasFingerprints = _fingerprintTemplateCache.Count > 0;

        _clockPunchButton.Enabled = readerReady && hasFingerprints;
        _statusLabel.ForeColor = readerReady && hasFingerprints ? Theme.Success : Theme.Error;

        if (!readerReady)
        {
            _statusLabel.Text = $"{ApiModeLabel()} Huellas sincronizadas: {_fingerprintTemplateCache.Count}. Lector no disponible.";
            return;
        }

        if (!hasFingerprints)
        {
            _statusLabel.Text = $"{ApiModeLabel()} Lector: {_fingerprintReader.Name} listo. No hay huellas sincronizadas.";
            return;
        }

        _statusLabel.Text = $"{ApiModeLabel()} Lector: {_fingerprintReader.Name} listo. Huellas sincronizadas: {_fingerprintTemplateCache.Count}.";
    }
}
