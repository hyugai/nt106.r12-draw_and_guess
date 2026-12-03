using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Draw___Guess.Controls;

namespace Draw___Guess.Controls;

/// <summary>
/// Khung chat tùy chỉnh GDI+ – nền xanh đậm bo góc, hiển thị tin nhắn,
/// ô nhập đáp án bo tròn ở dưới cùng.
/// </summary>
public class ChatPanel : UserControl
{
    private readonly RichTextBox _chatHistory;
    private readonly RoundedTextBox _chatInput;
    private Label _lblHeader = null!;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string HeaderText
    {
        get => _lblHeader.Text;
        set => _lblHeader.Text = value;
    }

    /// <summary>Event khi gửi tin nhắn.</summary>
    public event EventHandler<string>? MessageSent;

    public ChatPanel()
    {
        SetStyle(ControlStyles.ResizeRedraw | ControlStyles.OptimizedDoubleBuffer, true);
        BackColor = Color.Transparent;
        MinimumSize = new Size(180, 300);

        // ── Header ──
        _lblHeader = new Label
        {
            Text = "Khung chat",
            Font = ThemeColors.GetFont(11f, FontStyle.Bold),
            ForeColor = ThemeColors.TextWhite,
            BackColor = Color.Transparent,
            Dock = DockStyle.Top,
            Height = 35,
            TextAlign = ContentAlignment.MiddleCenter
        };

        // ── Chat history ──
        _chatHistory = new RichTextBox
        {
            ReadOnly = true,
            BackColor = Color.FromArgb(52, 46, 120), // Xanh đậm hơn nền
            ForeColor = Color.White,
            Font = ThemeColors.GetFont(9.5f),
            BorderStyle = BorderStyle.None,
            Dock = DockStyle.Fill,
            ScrollBars = RichTextBoxScrollBars.Vertical
        };

        // ── Input panel (ô nhập + nút gửi) ──
        var inputPanel = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 50,
            BackColor = Color.Transparent,
            Padding = new Padding(5, 5, 5, 5)
        };

        _chatInput = new RoundedTextBox
        {
            PlaceholderText = "Nhập đáp án tại đây",
            CornerRadius = 20,
            Dock = DockStyle.Fill,
            Height = 38
        };
        _chatInput.InnerTextBox.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                SendMessage();
            }
        };

        inputPanel.Controls.Add(_chatInput);

        // ── Assemble ──
        Controls.Add(_chatHistory);
        Controls.Add(inputPanel);
        Controls.Add(_lblHeader);
    }

    public void AppendMessage(string sender, string message, Color color)
    {
        if (InvokeRequired) { BeginInvoke(() => AppendMessage(sender, message, color)); return; }

        _chatHistory.SelectionStart = _chatHistory.TextLength;
        _chatHistory.SelectionColor = color;

        string prefix = string.IsNullOrEmpty(sender) ? "" : $"{sender}: ";
        _chatHistory.AppendText($"{prefix}{message}\n");
        _chatHistory.ScrollToCaret();
    }

    public void AppendSystemMessage(string message)
    {
        AppendMessage("", message, Color.Gold);
    }

    private void SendMessage()
    {
        string text = _chatInput.GetActualText().Trim();
        if (string.IsNullOrEmpty(text)) return;
        MessageSent?.Invoke(this, text);
        _chatInput.ClearText();
    }

    public void ClearChat()
    {
        _chatHistory.Clear();
    }
}
