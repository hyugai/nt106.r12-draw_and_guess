using System;
using System.ComponentModel;
using System.Windows.Forms;
using Draw___Guess.Controls;
using Draw___Guess.Services;

namespace Draw___Guess.Room;

[ToolboxItem(true)]
public partial class UcGameBoard : UserControl
{
    private readonly ToolButton[] _toolButtons;
    private readonly ColorSwatch[] _swatches;
    private readonly ToolTip _toolTip = new();

    public UcGameBoard()
    {
        InitializeComponent();
        Draw___Guess.Theme.FontLoader.ApplyFont(this);
        DoubleBuffered = true;

        _toolButtons = [tbPen, tbLine, tbEllipse, tbRect, tbFill, tbEraser];
        _swatches = [swBlack, swRed, swOrange, swYellow, swGreen, swBlue, swPurple, swPink];

        foreach (var tb in _toolButtons)
            tb.Click += ToolButton_Click;

        foreach (var sw in _swatches)
            sw.Click += Swatch_Click;

        btnUndo.Click += (s, e) => drawingCanvas.RequestUndo();
        btnClear.Click += (s, e) => drawingCanvas.RequestClear();
        drawingCanvas.HistoryChanged += UpdateUndoButtonState;
        drawingCanvas.ReadOnlyChanged += UpdateUndoButtonState;

        _toolTip.SetToolTip(tbPen, "Bút vẽ");
        _toolTip.SetToolTip(tbLine, "Đường thẳng");
        _toolTip.SetToolTip(tbEllipse, "Hình tròn / elip");
        _toolTip.SetToolTip(tbRect, "Hình chữ nhật");
        _toolTip.SetToolTip(tbFill, "Tô màu");
        _toolTip.SetToolTip(tbEraser, "Tẩy xóa");
        _toolTip.SetToolTip(btnUndo, "Hoàn tác (Ctrl+Z)");
        _toolTip.SetToolTip(btnClear, "Xóa toàn bộ");
        pnlTools.SizeChanged += (_, _) => LayoutActionButtons();
        LayoutActionButtons();
        UpdateUndoButtonState();
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public DrawingCanvas Canvas => drawingCanvas;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public HintPill HintBar => hintPill;

    public void SetDrawerName(string drawerName)
    {
        hintPill.DrawerText = string.IsNullOrWhiteSpace(drawerName)
            ? "Đang chờ…"
            : $"{drawerName} đang vẽ…";
    }

    public void SetDrawerRound(DrawerRoundStartPayload payload, string drawerName, ChatBox? chatBox = null)
    {
        if (payload == null) return;
        SetDrawerName(drawerName);
        if (!string.Equals(payload.Role, "drawer", StringComparison.OrdinalIgnoreCase))
        {
            SetState(HintMode.GuesserHint, payload.HintDisplay, isDrawer: false, chatBox: chatBox);
            return;
        }
        SetState(HintMode.DrawerWord, payload.Word, isDrawer: true, chatBox: chatBox);
    }

    public void SetGuesserRound(GuesserRoundStartPayload payload, string drawerName, ChatBox? chatBox = null)
    {
        if (payload == null) return;
        SetDrawerName(drawerName);
        SetState(HintMode.GuesserHint, payload.HintDisplay, isDrawer: false, chatBox: chatBox);
    }

    public void SetState(HintMode mode, string wordOrHint, bool isDrawer, ChatBox? chatBox = null)
    {
        wordOrHint ??= string.Empty;
        bool downgradedFromDrawerWord = !isDrawer && mode == HintMode.DrawerWord;
        if (downgradedFromDrawerWord)
        {
            mode = HintMode.GuesserHint;
        }

        hintPill.Mode = mode;
        hintPill.HintText = mode switch
        {
            HintMode.DrawerPicking => "Từ cần đoán",
            HintMode.GuesserHint => downgradedFromDrawerWord ? WordHintGenerator.GenerateHintDisplay(wordOrHint, 0) : wordOrHint,
            HintMode.DrawerWord => wordOrHint,
            _ => "######"
        };

        drawingCanvas.IsReadOnly = !isDrawer;
        pnlTools.Visible = isDrawer;
        UpdateUndoButtonState();

        if (chatBox != null)
        {
            chatBox.IsInputEnabled = !isDrawer;
        }
    }

    private void LayoutActionButtons()
    {
        const int gap = 4;
        const int bottomMargin = 6;
        int minUndoTop = swPink.Bottom + 4;
        int bottomUndoTop = pnlTools.ClientSize.Height - btnClear.Height - btnUndo.Height - gap - bottomMargin;
        btnUndo.Top = Math.Max(minUndoTop, bottomUndoTop);
        btnClear.Top = btnUndo.Bottom + gap;
    }

    private void UpdateUndoButtonState()
    {
        btnUndo.Enabled = !drawingCanvas.IsReadOnly && drawingCanvas.CanUndo;
        btnClear.Enabled = !drawingCanvas.IsReadOnly;
        btnUndo.Cursor = btnUndo.Enabled ? Cursors.Hand : Cursors.Default;
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == (Keys.Control | Keys.Z) && Visible && !drawingCanvas.IsReadOnly)
        {
            return drawingCanvas.RequestUndo();
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    private void ToolButton_Click(object? sender, EventArgs e)
    {
        if (sender is not ToolButton clicked) return;
        foreach (var tb in _toolButtons)
            tb.Selected = tb == clicked;
        drawingCanvas.CurrentTool = clicked.Tool;
    }

    private void Swatch_Click(object? sender, EventArgs e)
    {
        if (sender is not ColorSwatch clicked) return;
        foreach (var sw in _swatches)
            sw.Selected = sw == clicked;
        drawingCanvas.BrushColor = clicked.SwatchColor;
    }
}
