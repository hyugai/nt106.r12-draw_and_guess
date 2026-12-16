using System.Drawing;
using System.Windows.Forms;
using Draw___Guess.Controls;

namespace Draw___Guess.Theme;

public static class Theme
{
    public static readonly Color Bg = ColorTranslator.FromHtml("#5B58C9");
    public static readonly Color BgDeep = ColorTranslator.FromHtml("#2F2E94");
    public static readonly Color Pink = ColorTranslator.FromHtml("#E88BEB");
    public static readonly Color PinkHover = ColorTranslator.FromHtml("#F2A5F4");
    public static readonly Color PinkSoft = ColorTranslator.FromHtml("#F7A8F4");
    public static readonly Color Lavender = ColorTranslator.FromHtml("#EEEBFF");
    public static readonly Color Ink = ColorTranslator.FromHtml("#2A2A7A");
    public static readonly Color White = Color.White;
    public static readonly Color Online = ColorTranslator.FromHtml("#22C55E");
    public static readonly Color Border = ColorTranslator.FromHtml("#C9C4FF");

    public static readonly Color[] Brush =
    [
        Color.Black,
        ColorTranslator.FromHtml("#EF4444"),
        ColorTranslator.FromHtml("#F97316"),
        ColorTranslator.FromHtml("#FACC15"),
        ColorTranslator.FromHtml("#22C55E"),
        ColorTranslator.FromHtml("#3B82F6"),
        ColorTranslator.FromHtml("#8B5CF6"),
        ColorTranslator.FromHtml("#EC4899")
    ];

    private static readonly Lazy<Icon?> CachedAppIcon = new(() =>
    {
        try
        {
            return Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        }
        catch
        {
            return null;
        }
    });

    public static Icon? AppIcon => CachedAppIcon.Value;

    public static bool ConfirmExitApplication()
        => MessageBox.Show(
            "Bạn có chắc chắn muốn thoát ứng dụng?",
            "Xác nhận thoát",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question) == DialogResult.Yes;

    public static int AvatarIndexForUser(Guid userId)
        => userId.ToByteArray()[0] % AvatarBox.IconPoolCount;

    public static RoundedPanel CreateCard(Color fillColor, int radius = 22, Padding? padding = null) => new()
    {
        BackColor = Color.Transparent,
        FillColor = fillColor,
        BorderColor = Border,
        BorderWidth = 2f,
        CornerRadius = radius,
        DrawShadow = false,
        Dock = DockStyle.Fill,
        Padding = padding ?? new Padding(16)
    };

    public static RoundedButton CreatePrimaryButton(string text, int width = 124) => new()
    {
        Text = text,
        Size = new Size(width, 38),
        CornerRadius = 12,
        NormalColor = Pink,
        HoverColor = PinkHover,
        PressedColor = Color.FromArgb(210, 110, 215),
        BorderColor = White,
        BorderWidth = 1.5f,
        ForeColor = White
    };

    public static RoundedButton CreateAccentButton(string text, int width = 112) => new()
    {
        Text = text,
        Size = new Size(width, 38),
        CornerRadius = 12,
        NormalColor = BgDeep,
        HoverColor = Color.FromArgb(75, 72, 184),
        PressedColor = Color.FromArgb(36, 35, 118),
        BorderColor = White,
        BorderWidth = 1.5f,
        ForeColor = White
    };

    public static RoundedButton CreateSecondaryButton(string text, int width = 112) => new()
    {
        Text = text,
        Size = new Size(width, 38),
        CornerRadius = 12,
        NormalColor = White,
        HoverColor = Color.FromArgb(228, 224, 255),
        PressedColor = Color.FromArgb(212, 206, 250),
        BorderColor = Border,
        BorderWidth = 1.5f,
        ForeColor = Ink
    };

    public static void StyleOwnerDrawListBox(ListBox listBox)
    {
        listBox.Dock = DockStyle.Fill;
        listBox.BorderStyle = BorderStyle.None;
        listBox.BackColor = White;
        listBox.ForeColor = Ink;
        listBox.DrawMode = DrawMode.OwnerDrawFixed;
        listBox.ItemHeight = 36;
        listBox.IntegralHeight = false;
        listBox.DrawItem += (_, e) =>
        {
            if (e.Index < 0 || e.Index >= listBox.Items.Count) return;
            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            using var bg = new SolidBrush(selected ? Color.FromArgb(228, 224, 255) : White);
            e.Graphics.FillRectangle(bg, e.Bounds);

            var textRect = new Rectangle(e.Bounds.X + 10, e.Bounds.Y, Math.Max(0, e.Bounds.Width - 20), e.Bounds.Height);
            string text = listBox.GetItemText(listBox.Items[e.Index]) ?? string.Empty;
            TextRenderer.DrawText(
                e.Graphics,
                text,
                listBox.Font,
                textRect,
                Ink,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        };
    }

    public static void StyleOwnerDrawComboBox(ComboBox comboBox)
    {
        comboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        comboBox.FlatStyle = FlatStyle.Flat;
        comboBox.BackColor = White;
        comboBox.ForeColor = Ink;
        comboBox.DrawMode = DrawMode.OwnerDrawFixed;
        comboBox.ItemHeight = 28;
        comboBox.DrawItem += (_, e) =>
        {
            bool isEditBox = (e.State & DrawItemState.ComboBoxEdit) == DrawItemState.ComboBoxEdit;
            bool selected = !isEditBox && (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            using var bg = new SolidBrush(selected ? Color.FromArgb(228, 224, 255) : White);
            e.Graphics.FillRectangle(bg, e.Bounds);

            if (e.Index >= 0 && e.Index < comboBox.Items.Count)
            {
                string text = comboBox.GetItemText(comboBox.Items[e.Index]) ?? string.Empty;
                var textRect = new Rectangle(e.Bounds.X + 8, e.Bounds.Y, Math.Max(0, e.Bounds.Width - 12), e.Bounds.Height);
                TextRenderer.DrawText(
                    e.Graphics,
                    text,
                    comboBox.Font,
                    textRect,
                    Ink,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            }
        };
    }
}
