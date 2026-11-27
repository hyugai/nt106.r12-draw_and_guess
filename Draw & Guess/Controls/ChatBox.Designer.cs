#nullable enable
using System.Drawing;
using System.Windows.Forms;

namespace Draw___Guess.Controls;

partial class ChatBox
{
    private System.ComponentModel.IContainer? components = null;
    private Label _lblHeader = null!;
    private Panel _pnlMessages = null!;
    private PlaceholderTextBox _txtInput = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        _lblHeader = new Label();
        _pnlMessages = new Panel();
        _txtInput = new PlaceholderTextBox();
        SuspendLayout();
        //
        // _lblHeader
        //
        _lblHeader.BackColor = Color.FromArgb(47, 46, 148);
        _lblHeader.Dock = DockStyle.Top;
        _lblHeader.Font = new Font("Arial", 10.5F, FontStyle.Bold, GraphicsUnit.Point);
        _lblHeader.ForeColor = Color.White;
        _lblHeader.Location = new Point(8, 8);
        _lblHeader.Name = "_lblHeader";
        _lblHeader.Size = new Size(214, 34);
        _lblHeader.TabIndex = 0;
        _lblHeader.Text = "Khung chat";
        _lblHeader.TextAlign = ContentAlignment.MiddleCenter;
        //
        // _pnlMessages
        //
        _pnlMessages.AutoScroll = true;
        _pnlMessages.BackColor = Color.FromArgb(47, 46, 148);
        _pnlMessages.Dock = DockStyle.Fill;
        _pnlMessages.Location = new Point(8, 42);
        _pnlMessages.Name = "_pnlMessages";
        _pnlMessages.Padding = new Padding(4, 6, 4, 6);
        _pnlMessages.Size = new Size(214, 314);
        _pnlMessages.TabIndex = 1;
        //
        // _txtInput
        //
        _txtInput.AutoUpperCase = false;
        _txtInput.BorderColor = Color.FromArgb(201, 196, 255);
        _txtInput.CornerRadius = 12;
        _txtInput.Dock = DockStyle.Bottom;
        _txtInput.FillColor = Color.FromArgb(238, 235, 255);
        _txtInput.Font = new Font("Arial", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        _txtInput.IsPassword = false;
        _txtInput.Location = new Point(8, 356);
        _txtInput.MaxLength = 120;
        _txtInput.Multiline = false;
        _txtInput.Name = "_txtInput";
        _txtInput.Padding = new Padding(10, 7, 10, 7);
        _txtInput.PlaceholderColor = Color.FromArgb(145, 143, 190);
        _txtInput.PlaceholderText = "Nhập đáp án tại đây";
        _txtInput.Size = new Size(214, 36);
        _txtInput.TabIndex = 2;
        _txtInput.TextColor = Color.FromArgb(42, 42, 122);
        //
        // ChatBox
        //
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(47, 46, 148);
        Controls.Add(_pnlMessages);
        Controls.Add(_txtInput);
        Controls.Add(_lblHeader);
        Name = "ChatBox";
        Padding = new Padding(8);
        Size = new Size(230, 400);
        ResumeLayout(false);
    }
}
