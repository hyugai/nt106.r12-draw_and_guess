namespace Draw___Guess.Controls;

// Widens the top-right profile panel to the left so that the whole username
// (and the optional detail line under it) fits.
// Names that still do not fit are shortened with an ellipsis; the label then shows the full name as a tooltip.
internal sealed class ProfileNameFitter
{
    private readonly Control _panel;
    private readonly Label _name;
    private readonly Control _afterName;
    private readonly Control? _beforePanel;
    private readonly Label? _detail;
    private readonly int _baseWidth;

    // Create it after the form has been scaled for the display, so the base width is in real pixels.
    public ProfileNameFitter(Control panel, Label name, Control afterName, Control? beforePanel = null, Label? detail = null)
    {
        _panel = panel;
        _name = name;
        _afterName = afterName;
        _beforePanel = beforePanel;
        _detail = detail;
        _baseWidth = name.Width;
        name.AutoEllipsis = true;
        name.UseMnemonic = false;

        // A label tall enough for two lines draws a shortened name too high, so keep it one line tall.
        var lineHeight = Math.Min(name.Height, LineHeight(name));
        name.SetBounds(name.Left, name.Top + (name.Height - lineHeight) / 2, name.Width, lineHeight);
        name.TextAlign = ContentAlignment.TopLeft;

        if (detail is null)
            return;

        // Stack the smaller detail line under the name and center both in the panel.
        detail.AutoEllipsis = true;
        detail.UseMnemonic = false;
        detail.TextAlign = ContentAlignment.TopLeft;
        var detailHeight = LineHeight(detail);
        name.Top = (panel.Height - lineHeight - detailHeight) / 2;
        detail.SetBounds(name.Left, name.Bottom, name.Width, detailHeight);
    }

    // The measured height can be below Font.Height, and then a label that shortens its text draws nothing.
    private static int LineHeight(Label label) =>
        Math.Max(TextRenderer.MeasureText("Ag", label.Font).Height, label.Font.Height);

    // The preferred width includes the label's own padding; without it the text is shortened too early.
    private static int TextWidth(Label label) =>
        Math.Max(TextRenderer.MeasureText(label.Text, label.Font).Width, label.PreferredWidth);

    // How far the panel currently extends beyond its designed width.
    public int ExtraWidth => _name.Width - _baseWidth;

    public void Fit(int maxExtraWidth)
    {
        var textWidth = TextWidth(_name);
        if (_detail is not null)
            textWidth = Math.Max(textWidth, TextWidth(_detail));
        var extra = Math.Clamp(textWidth - _baseWidth, 0, Math.Max(0, maxExtraWidth));
        var change = extra - ExtraWidth;
        if (change == 0)
            return;

        _panel.SetBounds(_panel.Left - change, _panel.Top, _panel.Width + change, _panel.Height);
        _name.Width += change;
        if (_detail is not null)
            _detail.Width = _name.Width;
        _afterName.Left += change;
        if (_beforePanel is not null)
            _beforePanel.Left -= change;
    }
}
