namespace ChecadorStil.WinForms.Ui;

internal static class Theme
{
    public static readonly Color Background = Color.FromArgb(246, 248, 251);
    public static readonly Color Surface = Color.White;
    public static readonly Color Text = Color.FromArgb(31, 41, 55);
    public static readonly Color MutedText = Color.FromArgb(86, 99, 115);
    public static readonly Color Primary = Color.FromArgb(0, 95, 184);
    public static readonly Color PrimaryHover = Color.FromArgb(0, 79, 153);
    public static readonly Color Border = Color.FromArgb(220, 226, 235);
    public static readonly Color Success = Color.FromArgb(23, 128, 77);
    public static readonly Color Error = Color.FromArgb(184, 38, 38);

    public static readonly Font TitleFont = new("Segoe UI Variable Display", 24F, FontStyle.Bold, GraphicsUnit.Point);
    public static readonly Font HeaderFont = new("Segoe UI Variable Text", 15F, FontStyle.Bold, GraphicsUnit.Point);
    public static readonly Font SubHeaderFont = new("Segoe UI Variable Text", 12F, FontStyle.Bold, GraphicsUnit.Point);
    public static readonly Font BodyFont = new("Segoe UI Variable Text", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
    public static readonly Font ButtonFont = new("Segoe UI Variable Text", 10.5F, FontStyle.Bold, GraphicsUnit.Point);

    public static Button PrimaryButton(string text)
    {
        Button button = BaseButton(text);
        button.BackColor = Primary;
        button.ForeColor = Color.White;
        button.FlatAppearance.MouseOverBackColor = PrimaryHover;
        button.EnabledChanged += (_, _) =>
        {
            button.BackColor = button.Enabled ? Primary : Color.FromArgb(225, 231, 239);
            button.ForeColor = button.Enabled ? Color.White : Color.FromArgb(94, 108, 125);
        };
        return button;
    }

    public static Button SecondaryButton(string text)
    {
        Button button = BaseButton(text);
        button.BackColor = Surface;
        button.ForeColor = Text;
        button.FlatAppearance.BorderColor = Border;
        button.FlatAppearance.BorderSize = 1;
        button.FlatAppearance.MouseOverBackColor = Color.FromArgb(236, 242, 249);
        return button;
    }

    public static TextBox TextBox()
    {
        return new TextBox
        {
            Font = BodyFont,
            BorderStyle = BorderStyle.FixedSingle,
            Height = 38,
            Margin = new Padding(0),
            Anchor = AnchorStyles.Left | AnchorStyles.Right
        };
    }

    public static Label Label(string text, Font? font = null, Color? color = null)
    {
        return new Label
        {
            Text = text,
            Font = font ?? BodyFont,
            ForeColor = color ?? Text,
            AutoSize = true,
            Margin = new Padding(0)
        };
    }

    public static RoundedPanel Card()
    {
        return new RoundedPanel
        {
            BackColor = Surface,
            BorderColor = Border,
            CornerRadius = 12,
            Padding = new Padding(26),
            Margin = new Padding(0)
        };
    }

    public static Label StatusLabel(string text)
    {
        return new Label
        {
            Text = text,
            Font = BodyFont,
            ForeColor = MutedText,
            AutoSize = false,
            Height = 42,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(14, 0, 14, 0)
        };
    }

    private static Button BaseButton(string text)
    {
        return new Button
        {
            Text = text,
            Font = ButtonFont,
            Height = 42,
            MinimumSize = new Size(160, 42),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false,
            Margin = new Padding(0)
        };
    }
}
