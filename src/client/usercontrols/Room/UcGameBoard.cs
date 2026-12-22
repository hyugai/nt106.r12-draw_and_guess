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
    private bool _layingOutTools;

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
        btnRedo.Click += (s, e) => drawingCanvas.RequestRedo();
        btnClear.Click += (s, e) =>
        {
            if (!drawingCanvas.IsReadOnly && ConfirmClear())
                drawingCanvas.RequestClear();
        };
        drawingCanvas.HistoryChanged += UpdateUndoButtonState;
        drawingCanvas.ReadOnlyChanged += UpdateUndoButtonState;

        Describe(tbPen, "Bút vẽ");
        Describe(tbLine, "Đường thẳng");
        Describe(tbEllipse, "Hình tròn / elip");
        Describe(tbRect, "Hình chữ nhật");
        Describe(tbFill, "Tô màu");
        Describe(tbEraser, "Tẩy xóa");
        Describe(btnUndo, "Hoàn tác (Ctrl+Z)");
        Describe(btnRedo, "Làm lại (Ctrl+Y)");
        Describe(btnClear, "Xóa toàn bộ");
        pnlTools.Layout += (_, _) => LayoutTools();
        LayoutTools();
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

    // Replaced by tests, which cannot answer a dialog.
    internal Func<bool> ConfirmClear = () => MessageBox.Show(
        "Xóa toàn bộ hình vẽ?", "Xóa bảng vẽ", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    // The tools are icons without text, so screen readers need a name too.
    private void Describe(ToolButton button, string text)
    {
        _toolTip.SetToolTip(button, text);
        button.AccessibleName = text;
        button.AccessibleRole = AccessibleRole.PushButton;
    }

    // One column of tools when it fits, otherwise two, so that undo, redo and clear stay reachable in a low window.
    private void LayoutTools()
    {
        if (_layingOutTools || tbPen.Height == 0)
            return;

        _layingOutTools = true;
        try
        {
            int margin = Math.Max(1, tbPen.Width / 6);
            Control[] actions = [btnUndo, btnRedo, btnClear];
            int columns = GroupHeight(_toolButtons, 1) + GroupHeight(_swatches, 1) + GroupHeight(actions, 1) + margin * 4
                <= pnlTools.ClientSize.Height ? 1 : 2;

            int top = Place(_toolButtons, columns, margin, margin);
            top = Place(_swatches, columns, margin, top + margin);
            Place(actions, columns, margin,
                Math.Max(top + margin, pnlTools.ClientSize.Height - GroupHeight(actions, columns) - margin));

            int width = columns * tbPen.Width + (columns + 1) * margin;
            if (pnlTools.Width != width)
                pnlTools.Width = width;
        }
        finally
        {
            _layingOutTools = false;
        }
    }

    private static int GroupHeight(Control[] controls, int columns)
        => (controls.Length + columns - 1) / columns * (controls[0].Height + 1);

    // Centers each control in its column and returns the bottom of the group.
    private int Place(Control[] controls, int columns, int margin, int top)
    {
        for (int i = 0; i < controls.Length; i++)
        {
            int column = i % columns;
            controls[i].Location = new Point(
                margin + column * (tbPen.Width + margin) + (tbPen.Width - controls[i].Width) / 2,
                top + i / columns * (controls[0].Height + 1));
        }
        return top + GroupHeight(controls, columns);
    }

    private void UpdateUndoButtonState()
    {
        btnUndo.Enabled = !drawingCanvas.IsReadOnly && drawingCanvas.CanUndo;
        btnRedo.Enabled = !drawingCanvas.IsReadOnly && drawingCanvas.CanRedo;
        btnClear.Enabled = !drawingCanvas.IsReadOnly;
        btnUndo.Cursor = btnUndo.Enabled ? Cursors.Hand : Cursors.Default;
        btnRedo.Cursor = btnRedo.Enabled ? Cursors.Hand : Cursors.Default;
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (Visible && !drawingCanvas.IsReadOnly)
        {
            if (keyData == (Keys.Control | Keys.Z))
                return drawingCanvas.RequestUndo();
            if (keyData is (Keys.Control | Keys.Y) or (Keys.Control | Keys.Shift | Keys.Z))
                return drawingCanvas.RequestRedo();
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
