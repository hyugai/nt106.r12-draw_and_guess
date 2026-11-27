using System;
using System.ComponentModel;
using System.Text;
using System.Windows.Forms;
using Draw___Guess.Controls;

namespace Draw___Guess.Room;

[ToolboxItem(true)]
public partial class UcGameBoard : UserControl
{
    private readonly ToolButton[] _toolButtons;
    private readonly ColorSwatch[] _swatches;

    public UcGameBoard()
    {
        InitializeComponent();
        DoubleBuffered = true;

        _toolButtons = [tbPen, tbLine, tbEllipse, tbRect, tbFill];
        _swatches = [swBlack, swRed, swOrange, swYellow, swGreen, swBlue, swPurple, swPink];

        foreach (var tb in _toolButtons)
            tb.Click += ToolButton_Click;

        foreach (var sw in _swatches)
            sw.Click += Swatch_Click;

        btnClear.Click += (s, e) => drawingCanvas.RequestClear();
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

    public void SetState(HintMode mode, string word, bool isDrawer, ChatBox? chatBox = null)
    {
        if (!isDrawer && mode == HintMode.DrawerWord)
        {
            mode = HintMode.GuesserHint;
        }

        hintPill.Mode = mode;
        hintPill.HintText = mode switch
        {
            HintMode.DrawerPicking => "Từ cần đoán",
            HintMode.GuesserHint => MaskWord(word),
            HintMode.DrawerWord => word,
            _ => "######"
        };

        drawingCanvas.IsReadOnly = !isDrawer;
        pnlTools.Visible = isDrawer;

        if (chatBox != null)
        {
            chatBox.IsInputEnabled = !isDrawer;
        }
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

    private static string MaskWord(string word)
    {
        if (string.IsNullOrWhiteSpace(word)) return string.Empty;
        string[] parts = word.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var sb = new StringBuilder();
        for (int p = 0; p < parts.Length; p++)
        {
            if (p > 0) sb.Append(' ');
            string part = parts[p];
            for (int i = 0; i < part.Length; i++)
            {
                sb.Append('_');
            }
        }
        return sb.ToString();
    }
}
