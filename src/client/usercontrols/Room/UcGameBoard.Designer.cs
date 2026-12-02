using System.Drawing;
using System.Windows.Forms;
using Draw___Guess.Controls;

namespace Draw___Guess.Room;

partial class UcGameBoard
{
#nullable enable
    private System.ComponentModel.IContainer? components = null;
#nullable disable

    private HintPill hintPill = null!;
    private Panel pnlBoardBody = null!;
    private RoundedPanel pnlTools = null!;
    private ToolButton tbPen = null!;
    private ToolButton tbLine = null!;
    private ToolButton tbEllipse = null!;
    private ToolButton tbRect = null!;
    private ToolButton tbFill = null!;
    private ColorSwatch swBlack = null!;
    private ColorSwatch swRed = null!;
    private ColorSwatch swOrange = null!;
    private ColorSwatch swYellow = null!;
    private ColorSwatch swGreen = null!;
    private ColorSwatch swBlue = null!;
    private ColorSwatch swPurple = null!;
    private ColorSwatch swPink = null!;
    private ToolButton btnUndo = null!;
    private ToolButton btnClear = null!;
    private DrawingCanvas drawingCanvas = null!;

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
        hintPill = new HintPill();
        pnlBoardBody = new Panel();
        drawingCanvas = new DrawingCanvas();
        pnlTools = new RoundedPanel();
        btnUndo = new ToolButton();
        btnClear = new ToolButton();
        swPink = new ColorSwatch();
        swPurple = new ColorSwatch();
        swBlue = new ColorSwatch();
        swGreen = new ColorSwatch();
        swYellow = new ColorSwatch();
        swOrange = new ColorSwatch();
        swRed = new ColorSwatch();
        swBlack = new ColorSwatch();
        tbFill = new ToolButton();
        tbRect = new ToolButton();
        tbEllipse = new ToolButton();
        tbLine = new ToolButton();
        tbPen = new ToolButton();
        pnlBoardBody.SuspendLayout();
        pnlTools.SuspendLayout();
        SuspendLayout();

        // 
        // hintPill
        // 
        hintPill.BackColor = Color.Transparent;
        hintPill.BorderColor = Color.FromArgb(201, 196, 255);
        hintPill.BorderWidth = 1.5F;
        hintPill.CornerRadius = 21;
        hintPill.Dock = DockStyle.Top;
        hintPill.DrawShadow = false;
        hintPill.DrawerText = "Nhóm 6 đang vẽ…";
        hintPill.FillColor = Color.FromArgb(47, 46, 148);
        hintPill.Font = new Font("Arial", 10F, FontStyle.Bold, GraphicsUnit.Point);
        hintPill.ForeColor = Color.White;
        hintPill.HintText = "___ ___";
        hintPill.Location = new Point(0, 0);
        hintPill.Mode = HintMode.GuesserHint;
        hintPill.Name = "hintPill";
        hintPill.Size = new Size(560, 44);
        hintPill.TabIndex = 0;

        // 
        // pnlBoardBody
        // 
        pnlBoardBody.BackColor = Color.Transparent;
        pnlBoardBody.Controls.Add(drawingCanvas);
        pnlBoardBody.Controls.Add(pnlTools);
        pnlBoardBody.Dock = DockStyle.Fill;
        pnlBoardBody.Location = new Point(0, 44);
        pnlBoardBody.Name = "pnlBoardBody";
        pnlBoardBody.Padding = new Padding(0, 8, 0, 0);
        pnlBoardBody.Size = new Size(560, 442);
        pnlBoardBody.TabIndex = 1;

        // 
        // pnlTools
        // 
        pnlTools.BackColor = Color.Transparent;
        pnlTools.BorderColor = Color.FromArgb(201, 196, 255);
        pnlTools.BorderWidth = 1F;
        pnlTools.Controls.Add(btnClear);
        pnlTools.Controls.Add(btnUndo);
        pnlTools.Controls.Add(swPink);
        pnlTools.Controls.Add(swPurple);
        pnlTools.Controls.Add(swBlue);
        pnlTools.Controls.Add(swGreen);
        pnlTools.Controls.Add(swYellow);
        pnlTools.Controls.Add(swOrange);
        pnlTools.Controls.Add(swRed);
        pnlTools.Controls.Add(swBlack);
        pnlTools.Controls.Add(tbFill);
        pnlTools.Controls.Add(tbRect);
        pnlTools.Controls.Add(tbEllipse);
        pnlTools.Controls.Add(tbLine);
        pnlTools.Controls.Add(tbPen);
        pnlTools.CornerRadius = 16;
        pnlTools.Dock = DockStyle.Left;
        pnlTools.DrawShadow = false;
        pnlTools.FillColor = Color.FromArgb(238, 235, 255);
        pnlTools.Location = new Point(0, 8);
        pnlTools.Name = "pnlTools";
        pnlTools.Padding = new Padding(4, 6, 4, 6);
        pnlTools.Size = new Size(40, 434);
        pnlTools.TabIndex = 0;

        // 
        // tbPen
        // 
        tbPen.BackColor = Color.Transparent;
        tbPen.Cursor = Cursors.Hand;
        tbPen.ForeColor = Color.FromArgb(47, 46, 148);
        tbPen.Location = new Point(5, 8);
        tbPen.Name = "tbPen";
        tbPen.Selected = true;
        tbPen.Size = new Size(30, 30);
        tbPen.TabIndex = 0;
        tbPen.Tool = DrawTool.Pen;

        // 
        // tbLine
        // 
        tbLine.BackColor = Color.Transparent;
        tbLine.Cursor = Cursors.Hand;
        tbLine.ForeColor = Color.FromArgb(47, 46, 148);
        tbLine.Location = new Point(5, 40);
        tbLine.Name = "tbLine";
        tbLine.Selected = false;
        tbLine.Size = new Size(30, 30);
        tbLine.TabIndex = 1;
        tbLine.Tool = DrawTool.Line;

        // 
        // tbEllipse
        // 
        tbEllipse.BackColor = Color.Transparent;
        tbEllipse.Cursor = Cursors.Hand;
        tbEllipse.ForeColor = Color.FromArgb(47, 46, 148);
        tbEllipse.Location = new Point(5, 72);
        tbEllipse.Name = "tbEllipse";
        tbEllipse.Selected = false;
        tbEllipse.Size = new Size(30, 30);
        tbEllipse.TabIndex = 2;
        tbEllipse.Tool = DrawTool.Ellipse;

        // 
        // tbRect
        // 
        tbRect.BackColor = Color.Transparent;
        tbRect.Cursor = Cursors.Hand;
        tbRect.ForeColor = Color.FromArgb(47, 46, 148);
        tbRect.Location = new Point(5, 104);
        tbRect.Name = "tbRect";
        tbRect.Selected = false;
        tbRect.Size = new Size(30, 30);
        tbRect.TabIndex = 3;
        tbRect.Tool = DrawTool.Rect;

        // 
        // tbFill
        // 
        tbFill.BackColor = Color.Transparent;
        tbFill.Cursor = Cursors.Hand;
        tbFill.ForeColor = Color.FromArgb(47, 46, 148);
        tbFill.Location = new Point(5, 136);
        tbFill.Name = "tbFill";
        tbFill.Selected = false;
        tbFill.Size = new Size(30, 30);
        tbFill.TabIndex = 4;
        tbFill.Tool = DrawTool.Fill;

        // 
        // swBlack
        // 
        swBlack.BackColor = Color.Transparent;
        swBlack.Cursor = Cursors.Hand;
        swBlack.Location = new Point(9, 176);
        swBlack.Name = "swBlack";
        swBlack.Selected = true;
        swBlack.Size = new Size(22, 22);
        swBlack.SwatchColor = Color.Black;
        swBlack.TabIndex = 5;

        // 
        // swRed
        // 
        swRed.BackColor = Color.Transparent;
        swRed.Cursor = Cursors.Hand;
        swRed.Location = new Point(9, 200);
        swRed.Name = "swRed";
        swRed.Selected = false;
        swRed.Size = new Size(22, 22);
        swRed.SwatchColor = Color.FromArgb(239, 68, 68);
        swRed.TabIndex = 6;

        // 
        // swOrange
        // 
        swOrange.BackColor = Color.Transparent;
        swOrange.Cursor = Cursors.Hand;
        swOrange.Location = new Point(9, 224);
        swOrange.Name = "swOrange";
        swOrange.Selected = false;
        swOrange.Size = new Size(22, 22);
        swOrange.SwatchColor = Color.FromArgb(249, 115, 22);
        swOrange.TabIndex = 7;

        // 
        // swYellow
        // 
        swYellow.BackColor = Color.Transparent;
        swYellow.Cursor = Cursors.Hand;
        swYellow.Location = new Point(9, 248);
        swYellow.Name = "swYellow";
        swYellow.Selected = false;
        swYellow.Size = new Size(22, 22);
        swYellow.SwatchColor = Color.FromArgb(250, 204, 21);
        swYellow.TabIndex = 8;

        // 
        // swGreen
        // 
        swGreen.BackColor = Color.Transparent;
        swGreen.Cursor = Cursors.Hand;
        swGreen.Location = new Point(9, 272);
        swGreen.Name = "swGreen";
        swGreen.Selected = false;
        swGreen.Size = new Size(22, 22);
        swGreen.SwatchColor = Color.FromArgb(34, 197, 94);
        swGreen.TabIndex = 9;

        // 
        // swBlue
        // 
        swBlue.BackColor = Color.Transparent;
        swBlue.Cursor = Cursors.Hand;
        swBlue.Location = new Point(9, 296);
        swBlue.Name = "swBlue";
        swBlue.Selected = false;
        swBlue.Size = new Size(22, 22);
        swBlue.SwatchColor = Color.FromArgb(59, 130, 246);
        swBlue.TabIndex = 10;

        // 
        // swPurple
        // 
        swPurple.BackColor = Color.Transparent;
        swPurple.Cursor = Cursors.Hand;
        swPurple.Location = new Point(9, 320);
        swPurple.Name = "swPurple";
        swPurple.Selected = false;
        swPurple.Size = new Size(22, 22);
        swPurple.SwatchColor = Color.FromArgb(139, 92, 246);
        swPurple.TabIndex = 11;

        // 
        // swPink
        // 
        swPink.BackColor = Color.Transparent;
        swPink.Cursor = Cursors.Hand;
        swPink.Location = new Point(9, 344);
        swPink.Name = "swPink";
        swPink.Selected = false;
        swPink.Size = new Size(22, 22);
        swPink.SwatchColor = Color.FromArgb(236, 72, 153);
        swPink.TabIndex = 12;

        // 
        // btnUndo
        // 
        btnUndo.BackColor = Color.Transparent;
        btnUndo.Cursor = Cursors.Hand;
        btnUndo.ForeColor = Color.FromArgb(47, 46, 148);
        btnUndo.Location = new Point(5, 370);
        btnUndo.Name = "btnUndo";
        btnUndo.Selected = false;
        btnUndo.Size = new Size(30, 30);
        btnUndo.TabIndex = 13;
        btnUndo.Tool = DrawTool.Undo;

        // 
        // btnClear
        // 
        btnClear.BackColor = Color.Transparent;
        btnClear.Cursor = Cursors.Hand;
        btnClear.ForeColor = Color.FromArgb(47, 46, 148);
        btnClear.Location = new Point(5, 402);
        btnClear.Name = "btnClear";
        btnClear.Selected = false;
        btnClear.Size = new Size(30, 30);
        btnClear.TabIndex = 14;
        btnClear.Tool = DrawTool.Clear;

        // 
        // drawingCanvas
        // 
        drawingCanvas.BackColor = Color.White;
        drawingCanvas.BrushColor = Color.Black;
        drawingCanvas.BrushSize = 4F;
        drawingCanvas.CornerRadius = 20;
        drawingCanvas.CurrentTool = DrawTool.Pen;
        drawingCanvas.Dock = DockStyle.Fill;
        drawingCanvas.IsReadOnly = false;
        drawingCanvas.Location = new Point(40, 8);
        drawingCanvas.Name = "drawingCanvas";
        drawingCanvas.Size = new Size(520, 434);
        drawingCanvas.TabIndex = 1;

        // 
        // UcGameBoard
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.Transparent;
        Controls.Add(pnlBoardBody);
        Controls.Add(hintPill);
        Name = "UcGameBoard";
        Size = new Size(560, 486);
        pnlBoardBody.ResumeLayout(false);
        pnlTools.ResumeLayout(false);
        ResumeLayout(false);
    }
}
