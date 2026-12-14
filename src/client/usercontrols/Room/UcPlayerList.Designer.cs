using System.Drawing;
using System.Windows.Forms;
using Draw___Guess.Controls;

namespace Draw___Guess.Room;

partial class UcPlayerList
{
#nullable enable
    private System.ComponentModel.IContainer? components = null;
#nullable disable

    private RoundedPanel pnlRoot = null!;
    private Label lblHeader = null!;
    private FlowLayoutPanel pnlCards = null!;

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
        pnlRoot = new RoundedPanel();
        pnlCards = new FlowLayoutPanel();
        lblHeader = new Label();
        pnlRoot.SuspendLayout();
        SuspendLayout();

        // 
        // pnlRoot
        // 
        pnlRoot.BackColor = Color.Transparent;
        pnlRoot.BorderColor = Color.FromArgb(201, 196, 255);
        pnlRoot.BorderWidth = 1.5F;
        pnlRoot.Controls.Add(pnlCards);
        pnlRoot.Controls.Add(lblHeader);
        pnlRoot.CornerRadius = 24;
        pnlRoot.Dock = DockStyle.Fill;
        pnlRoot.DrawShadow = false;
        pnlRoot.FillColor = Color.FromArgb(47, 46, 148);
        pnlRoot.Location = new Point(0, 0);
        pnlRoot.Name = "pnlRoot";
        pnlRoot.Padding = new Padding(8);
        pnlRoot.Size = new Size(190, 480);
        pnlRoot.TabIndex = 0;

        // 
        // lblHeader
        // 
        lblHeader.BackColor = Color.Transparent;
        lblHeader.Dock = DockStyle.Top;
        lblHeader.Font = new Font("Arial", 10.5F, FontStyle.Bold, GraphicsUnit.Point);
        lblHeader.ForeColor = Color.White;
        lblHeader.Location = new Point(8, 8);
        lblHeader.Name = "lblHeader";
        lblHeader.Size = new Size(174, 34);
        lblHeader.TabIndex = 0;
        lblHeader.Text = "Người chơi (3/8)";
        lblHeader.TextAlign = ContentAlignment.MiddleCenter;

        // 
        // pnlCards
        // 
        pnlCards.AutoScroll = true;
        pnlCards.BackColor = Color.Transparent;
        pnlCards.Dock = DockStyle.Fill;
        pnlCards.FlowDirection = FlowDirection.TopDown;
        pnlCards.Location = new Point(8, 42);
        pnlCards.Name = "pnlCards";
        pnlCards.Padding = new Padding(2, 4, 2, 4);
        pnlCards.Size = new Size(174, 430);
        pnlCards.TabIndex = 1;
        pnlCards.WrapContents = false;

        // 
        // UcPlayerList
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.Transparent;
        Controls.Add(pnlRoot);
        Name = "UcPlayerList";
        Size = new Size(190, 480);
        pnlRoot.ResumeLayout(false);
        ResumeLayout(false);
    }
}
