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
    private ToolButton tbEraser = null!;
    private ColorSwatch swBlack = null!;
    private ColorSwatch swRed = null!;
    private ColorSwatch swOrange = null!;
    private ColorSwatch swYellow = null!;
    private ColorSwatch swGreen = null!;
    private ColorSwatch swBlue = null!;
    private ColorSwatch swPurple = null!;
    private ColorSwatch swPink = null!;
    private ToolButton btnUndo = null!;
    private ToolButton btnRedo = null!;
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
        btnRedo = new ToolButton();
        btnClear = new ToolButton();
        swPink = new ColorSwatch();
        swPurple = new ColorSwatch();
        swBlue = new ColorSwatch();
        swGreen = new ColorSwatch();
        swYellow = new ColorSwatch();
        swOrange = new ColorSwatch();
        swRed = new ColorSwatch();
        swBlack = new ColorSwatch();
        tbEraser = new ToolButton();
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
        hintPill.DrawerText = "Đang chờ…";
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
        pnlTools.Controls.Add(btnRedo);
        pnlTools.Controls.Add(btnUndo);
        pnlTools.Controls.Add(swPink);
        pnlTools.Controls.Add(swPurple);
        pnlTools.Controls.Add(swBlue);
        pnlTools.Controls.Add(swGreen);
        pnlTools.Controls.Add(swYellow);
        pnlTools.Controls.Add(swOrange);
        pnlTools.Controls.Add(swRed);
        pnlTools.Controls.Add(swBlack);
        pnlTools.Controls.Add(tbEraser);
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
        tbPen.Location = new Point(5, 6);
        tbPen.Name = "tbPen";
        tbPen.Selected = true;
        tbPen.Size = new Size(30, 26);
        tbPen.TabIndex = 0;
        tbPen.Tool = DrawTool.Pen;

        // 
        // tbLine
        // 
        tbLine.BackColor = Color.Transparent;
        tbLine.Cursor = Cursors.Hand;
        tbLine.ForeColor = Color.FromArgb(47, 46, 148);
        tbLine.Location = new Point(5, 33);
        tbLine.Name = "tbLine";
        tbLine.Selected = false;
        tbLine.Size = new Size(30, 26);
        tbLine.TabIndex = 1;
        tbLine.Tool = DrawTool.Line;

        // 
        // tbEllipse
        // 
        tbEllipse.BackColor = Color.Transparent;
        tbEllipse.Cursor = Cursors.Hand;
        tbEllipse.ForeColor = Color.FromArgb(47, 46, 148);
        tbEllipse.Location = new Point(5, 60);
        tbEllipse.Name = "tbEllipse";
        tbEllipse.Selected = false;
        tbEllipse.Size = new Size(30, 26);
        tbEllipse.TabIndex = 2;
        tbEllipse.Tool = DrawTool.Ellipse;

        // 
        // tbRect
        // 
        tbRect.BackColor = Color.Transparent;
        tbRect.Cursor = Cursors.Hand;
        tbRect.ForeColor = Color.FromArgb(47, 46, 148);
        tbRect.Location = new Point(5, 87);
        tbRect.Name = "tbRect";
        tbRect.Selected = false;
        tbRect.Size = new Size(30, 26);
        tbRect.TabIndex = 3;
        tbRect.Tool = DrawTool.Rect;

        // 
        // tbFill
        // 
        tbFill.BackColor = Color.Transparent;
        tbFill.Cursor = Cursors.Hand;
        tbFill.ForeColor = Color.FromArgb(47, 46, 148);
        tbFill.Location = new Point(5, 114);
        tbFill.Name = "tbFill";
        tbFill.Selected = false;
        tbFill.Size = new Size(30, 26);
        tbFill.TabIndex = 4;
        tbFill.Tool = DrawTool.Fill;

        // 
        // tbEraser
        // 
        tbEraser.BackColor = Color.Transparent;
        tbEraser.Cursor = Cursors.Hand;
        tbEraser.ForeColor = Color.FromArgb(47, 46, 148);
        tbEraser.Location = new Point(5, 141);
        tbEraser.Name = "tbEraser";
        tbEraser.Selected = false;
        tbEraser.Size = new Size(30, 26);
        tbEraser.TabIndex = 5;
        tbEraser.Tool = DrawTool.Eraser;

        // 
        // swBlack
        // 
        swBlack.BackColor = Color.Transparent;
        swBlack.Cursor = Cursors.Hand;
        swBlack.Location = new Point(10, 174);
        swBlack.Name = "swBlack";
        swBlack.Selected = true;
        swBlack.Size = new Size(20, 20);
        swBlack.SwatchColor = Color.Black;
        swBlack.TabIndex = 6;

        // 
        // swRed
        // 
        swRed.BackColor = Color.Transparent;
        swRed.Cursor = Cursors.Hand;
        swRed.Location = new Point(10, 195);
        swRed.Name = "swRed";
        swRed.Selected = false;
        swRed.Size = new Size(20, 20);
        swRed.SwatchColor = Color.FromArgb(239, 68, 68);
        swRed.TabIndex = 7;

        // 
        // swOrange
        // 
        swOrange.BackColor = Color.Transparent;
        swOrange.Cursor = Cursors.Hand;
        swOrange.Location = new Point(10, 216);
        swOrange.Name = "swOrange";
        swOrange.Selected = false;
        swOrange.Size = new Size(20, 20);
        swOrange.SwatchColor = Color.FromArgb(249, 115, 22);
        swOrange.TabIndex = 8;

        // 
        // swYellow
        // 
        swYellow.BackColor = Color.Transparent;
        swYellow.Cursor = Cursors.Hand;
        swYellow.Location = new Point(10, 237);
        swYellow.Name = "swYellow";
        swYellow.Selected = false;
        swYellow.Size = new Size(20, 20);
        swYellow.SwatchColor = Color.FromArgb(250, 204, 21);
        swYellow.TabIndex = 9;

        // 
        // swGreen
        // 
        swGreen.BackColor = Color.Transparent;
        swGreen.Cursor = Cursors.Hand;
        swGreen.Location = new Point(10, 258);
        swGreen.Name = "swGreen";
        swGreen.Selected = false;
        swGreen.Size = new Size(20, 20);
        swGreen.SwatchColor = Color.FromArgb(34, 197, 94);
        swGreen.TabIndex = 10;

        // 
        // swBlue
        // 
        swBlue.BackColor = Color.Transparent;
        swBlue.Cursor = Cursors.Hand;
        swBlue.Location = new Point(10, 279);
        swBlue.Name = "swBlue";
        swBlue.Selected = false;
        swBlue.Size = new Size(20, 20);
        swBlue.SwatchColor = Color.FromArgb(59, 130, 246);
        swBlue.TabIndex = 11;

        // 
        // swPurple
        // 
        swPurple.BackColor = Color.Transparent;
        swPurple.Cursor = Cursors.Hand;
        swPurple.Location = new Point(10, 300);
        swPurple.Name = "swPurple";
        swPurple.Selected = false;
        swPurple.Size = new Size(20, 20);
        swPurple.SwatchColor = Color.FromArgb(139, 92, 246);
        swPurple.TabIndex = 12;

        // 
        // swPink
        // 
        swPink.BackColor = Color.Transparent;
        swPink.Cursor = Cursors.Hand;
        swPink.Location = new Point(10, 321);
        swPink.Name = "swPink";
        swPink.Selected = false;
        swPink.Size = new Size(20, 20);
        swPink.SwatchColor = Color.FromArgb(236, 72, 153);
        swPink.TabIndex = 13;

        // 
        // btnUndo
        // 
        btnUndo.BackColor = Color.Transparent;
        btnUndo.Cursor = Cursors.Hand;
        btnUndo.ForeColor = Color.FromArgb(47, 46, 148);
        btnUndo.Location = new Point(5, 348);
        btnUndo.Name = "btnUndo";
        btnUndo.Selected = false;
        btnUndo.Size = new Size(30, 26);
        btnUndo.TabIndex = 14;
        btnUndo.Tool = DrawTool.Undo;

        // 
        // btnRedo
        // 
        btnRedo.BackColor = Color.Transparent;
        btnRedo.Cursor = Cursors.Hand;
        btnRedo.ForeColor = Color.FromArgb(47, 46, 148);
        btnRedo.Location = new Point(5, 376);
        btnRedo.Name = "btnRedo";
        btnRedo.Selected = false;
        btnRedo.Size = new Size(30, 26);
        btnRedo.TabIndex = 15;
        btnRedo.Tool = DrawTool.Redo;

        // 
        // btnClear
        // 
        btnClear.BackColor = Color.Transparent;
        btnClear.Cursor = Cursors.Hand;
        btnClear.ForeColor = Color.FromArgb(47, 46, 148);
        btnClear.Location = new Point(5, 404);
        btnClear.Name = "btnClear";
        btnClear.Selected = false;
        btnClear.Size = new Size(30, 26);
        btnClear.TabIndex = 16;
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
