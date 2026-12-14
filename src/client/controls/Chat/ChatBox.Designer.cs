#nullable enable
using System.Drawing;
using System.Windows.Forms;

namespace Draw___Guess.Controls;

partial class ChatBox
{
    private System.ComponentModel.IContainer? components = null;
    private RoundedPanel _pnlRoot = null!;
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
        _pnlRoot = new RoundedPanel();
        _lblHeader = new Label();
        _pnlMessages = new Panel();
        _txtInput = new PlaceholderTextBox();
        _pnlRoot.SuspendLayout();
        SuspendLayout();
        //
        // _pnlRoot
        //
        _pnlRoot.BackColor = Color.Transparent;
        _pnlRoot.BorderColor = Color.FromArgb(201, 196, 255);
        _pnlRoot.BorderWidth = 1.5F;
        _pnlRoot.Controls.Add(_pnlMessages);
        _pnlRoot.Controls.Add(_txtInput);
        _pnlRoot.Controls.Add(_lblHeader);
        _pnlRoot.CornerRadius = 24;
        _pnlRoot.Dock = DockStyle.Fill;
        _pnlRoot.DrawShadow = false;
        _pnlRoot.FillColor = Color.FromArgb(47, 46, 148);
        _pnlRoot.Location = new Point(0, 0);
        _pnlRoot.Name = "_pnlRoot";
        _pnlRoot.Padding = new Padding(8);
        _pnlRoot.Size = new Size(230, 400);
        _pnlRoot.TabIndex = 0;
        //
        // _lblHeader
        //
        _lblHeader.BackColor = Color.Transparent;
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
        _pnlMessages.BackColor = Color.Transparent;
        _pnlMessages.Dock = DockStyle.Fill;
        _pnlMessages.Location = new Point(8, 42);
        _pnlMessages.Name = "_pnlMessages";
        _pnlMessages.Padding = new Padding(4, 6, 4, 4);
        _pnlMessages.Size = new Size(214, 314);
        _pnlMessages.TabIndex = 1;
        //
        // _txtInput
        //
        _txtInput.AutoUpperCase = false;
        _txtInput.BackColor = Color.Transparent;
        _txtInput.BorderColor = Color.FromArgb(201, 196, 255);
        _txtInput.CornerRadius = 14;
        _txtInput.Dock = DockStyle.Bottom;
        _txtInput.FillColor = Color.FromArgb(238, 235, 255);
        _txtInput.Font = new Font("Arial", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        _txtInput.IsPassword = false;
        _txtInput.Location = new Point(8, 356);
        _txtInput.Margin = new Padding(0);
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
        BackColor = Color.Transparent;
        Controls.Add(_pnlRoot);
        Name = "ChatBox";
        Size = new Size(230, 400);
        _pnlRoot.ResumeLayout(false);
        ResumeLayout(false);
    }
}
