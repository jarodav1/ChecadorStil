using ChecadorStil.WinForms.Ui;

namespace ChecadorStil.WinForms;

internal sealed class AdminPasswordForm : Form
{
    private readonly TextBox _passwordTextBox;
    private readonly Label _messageLabel;

    public AdminPasswordForm()
    {
        Text = "Validacion";
        ClientSize = new Size(460, 300);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        BackColor = Theme.Background;
        Font = Theme.BodyFont;

        TableLayoutPanel root = new()
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(32),
            RowCount = 5,
            ColumnCount = 1
        };
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        _passwordTextBox = Theme.TextBox();
        _passwordTextBox.UseSystemPasswordChar = true;
        _passwordTextBox.Dock = DockStyle.Top;
        _passwordTextBox.Margin = new Padding(0, 8, 0, 0);
        _passwordTextBox.KeyDown += (_, args) =>
        {
            if (args.KeyCode == Keys.Enter)
            {
                ValidatePassword();
            }
        };

        _messageLabel = Theme.Label("", Theme.BodyFont, Theme.Error);
        _messageLabel.AutoSize = false;
        _messageLabel.Dock = DockStyle.Fill;
        _messageLabel.TextAlign = ContentAlignment.TopLeft;
        _messageLabel.Padding = new Padding(0, 16, 0, 0);

        FlowLayoutPanel buttons = new()
        {
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Margin = new Padding(0, 18, 0, 0)
        };

        Button acceptButton = Theme.PrimaryButton("Continuar");
        acceptButton.Width = 150;
        acceptButton.Click += (_, _) => ValidatePassword();

        Button cancelButton = Theme.SecondaryButton("Cancelar");
        cancelButton.Width = 130;
        cancelButton.Margin = new Padding(10, 0, 0, 0);
        cancelButton.Click += (_, _) => DialogResult = DialogResult.Cancel;

        buttons.Controls.Add(acceptButton);
        buttons.Controls.Add(cancelButton);

        Label title = Theme.Label("Contrasena de administrador", Theme.HeaderFont);
        title.Margin = new Padding(0, 0, 0, 8);
        Label subtitle = Theme.Label("Ingresa la contrasena para registrar huellas.", Theme.BodyFont, Theme.MutedText);
        subtitle.Margin = new Padding(0, 0, 0, 18);

        root.Controls.Add(title, 0, 0);
        root.Controls.Add(subtitle, 0, 1);
        root.Controls.Add(_passwordTextBox, 0, 2);
        root.Controls.Add(buttons, 0, 3);
        root.Controls.Add(_messageLabel, 0, 4);

        Controls.Add(root);
    }

    private void ValidatePassword()
    {
        if (_passwordTextBox.Text == AppSettings.AdminPassword)
        {
            DialogResult = DialogResult.OK;
            Close();
            return;
        }

        _messageLabel.Text = "Contrasena incorrecta.";
        _passwordTextBox.SelectAll();
        _passwordTextBox.Focus();
    }
}
