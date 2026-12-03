using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Draw___Guess.Services;

namespace Draw___Guess.Controls;

[ToolboxItem(true)]
public partial class ChatBox : UserControl
{
    private bool _isInputEnabled = true;

    public ChatBox()
    {
        InitializeComponent();
        Draw___Guess.Theme.FontLoader.ApplyFont(this);
        DoubleBuffered = true;
        SetStyle(ControlStyles.SupportsTransparentBackColor, true);
        _txtInput.KeyDown += TxtInput_KeyDown;
        _pnlMessages.Resize += (s, e) => RelayoutMessages();

        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
        {
            AddSamplePreviewMessages();
        }
    }

    [Category("DrawGuess"), DefaultValue("Khung chat")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string HeaderText
    {
        get => _lblHeader.Text;
        set { _lblHeader.Text = value ?? string.Empty; Invalidate(); }
    }

    [Category("DrawGuess"), DefaultValue("Nhập đáp án tại đây")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string InputPlaceholder
    {
        get => _txtInput.PlaceholderText;
        set { _txtInput.PlaceholderText = value ?? string.Empty; Invalidate(); }
    }

    [Category("DrawGuess"), DefaultValue(true)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool IsInputEnabled
    {
        get => _isInputEnabled;
        set
        {
            _isInputEnabled = value;
            _txtInput.Enabled = value;
            _txtInput.FillColor = value
                ? Color.FromArgb(238, 235, 255)
                : Color.FromArgb(196, 193, 224);
            Invalidate();
        }
    }

    public event Action<string>? MessageSubmitted;

    public void AddMessage(ChatMessage msg)
    {
        if (msg == null) return;
        if (InvokeRequired)
        {
            BeginInvoke(() => AddMessage(msg));
            return;
        }

        string text = msg.IsSystem
            ? msg.Text
            : $"{msg.Sender}: {msg.Text}";

        Color textColor = msg.IsCorrectGuess
            ? Color.FromArgb(34, 197, 94)
            : msg.IsSystem
                ? Color.FromArgb(247, 168, 244)
                : Color.White;

        var lbl = new Label
        {
            AutoSize = true,
            MaximumSize = new Size(Math.Max(80, _pnlMessages.ClientSize.Width - 14), 0),
            Font = Draw___Guess.Theme.FontLoader.GetFont(9f, msg.IsCorrectGuess || msg.IsSystem ? FontStyle.Bold : FontStyle.Regular),
            ForeColor = textColor,
            BackColor = Color.Transparent,
            Text = text,
            UseMnemonic = false,
            Margin = new Padding(2, 3, 2, 3),
            Padding = new Padding(2, 2, 2, 2)
        };

        int nextY = 4;
        if (_pnlMessages.Controls.Count > 0)
        {
            var last = _pnlMessages.Controls[_pnlMessages.Controls.Count - 1];
            nextY = last.Bottom + 4;
        }
        lbl.Location = new Point(4, nextY);
        _pnlMessages.Controls.Add(lbl);
        _pnlMessages.ScrollControlIntoView(lbl);
    }

    public void ClearMessages()
    {
        if (InvokeRequired)
        {
            BeginInvoke(ClearMessages);
            return;
        }
        _pnlMessages.Controls.Clear();
    }

    private void TxtInput_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter || !_isInputEnabled) return;
        string text = _txtInput.ActualText.Trim();
        e.SuppressKeyPress = true;
        if (string.IsNullOrEmpty(text)) return;

        _txtInput.Text = string.Empty;
        MessageSubmitted?.Invoke(text);
    }

    private void RelayoutMessages()
    {
        int maxW = Math.Max(80, _pnlMessages.ClientSize.Width - 14);
        int y = 4;
        foreach (Control c in _pnlMessages.Controls)
        {
            c.MaximumSize = new Size(maxW, 0);
            c.Location = new Point(4, y);
            y = c.Bottom + 4;
        }
    }

    private void AddSamplePreviewMessages()
    {
        AddMessage(new ChatMessage { Sender = "An", Text = "Con mèo?" });
        AddMessage(new ChatMessage { Sender = "Hệ thống", Text = "Bình đã đoán đúng!", IsSystem = true, IsCorrectGuess = true });
    }
}
