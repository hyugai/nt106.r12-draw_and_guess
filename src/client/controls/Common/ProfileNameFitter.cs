namespace Draw___Guess.Controls;

// Widens the top-right profile panel to the left so that the whole username fits on one line.
// Names that still do not fit are shortened with an ellipsis; the label then shows the full name as a tooltip.
internal sealed class ProfileNameFitter
{
    private readonly Control _panel;
    private readonly Label _name;
    private readonly Control _afterName;
    private readonly Control? _beforePanel;
    private readonly int _baseWidth;

    // Create it after the form has been scaled for the display, so the base width is in real pixels.
    public ProfileNameFitter(Control panel, Label name, Control afterName, Control? beforePanel = null)
    {
        _panel = panel;
        _name = name;
        _afterName = afterName;
        _beforePanel = beforePanel;
        _baseWidth = name.Width;
        name.AutoEllipsis = true;
        name.UseMnemonic = false;

        // A label tall enough for two lines draws a shortened name too high, so keep it one line tall.
        var lineHeight = Math.Min(name.Height, TextRenderer.MeasureText("Ag", name.Font).Height);
        name.SetBounds(name.Left, name.Top + (name.Height - lineHeight) / 2, name.Width, lineHeight);
        name.TextAlign = ContentAlignment.TopLeft;
    }

    // How far the panel currently extends beyond its designed width.
    public int ExtraWidth => _name.Width - _baseWidth;

    public void Fit(int maxExtraWidth)
    {
        var textWidth = TextRenderer.MeasureText(_name.Text, _name.Font).Width;
        var extra = Math.Clamp(textWidth - _baseWidth, 0, Math.Max(0, maxExtraWidth));
        var change = extra - ExtraWidth;
        if (change == 0)
            return;

        _panel.SetBounds(_panel.Left - change, _panel.Top, _panel.Width + change, _panel.Height);
        _name.Width += change;
        _afterName.Left += change;
        if (_beforePanel is not null)
            _beforePanel.Left -= change;
    }
}
