using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Draw___Guess.Controls;
using Draw___Guess.Models;

namespace Draw___Guess.Controls;

/// <summary>
/// Canvas wrapper – bọc DrawPanel trong khung bo góc trắng
/// với thanh thông tin từ khóa và toolbar bên trái theo design.
/// </summary>
public class GameCanvasPanel : UserControl
{
    private readonly Panel _headerBar;
    private readonly Label _lblStatus;
    private readonly Label _lblWord;
    private readonly Panel _toolStrip;
    private readonly Panel _canvasWrapper;

    // Các nút toolbar bên trái
    private readonly List<RoundedButton> _colorButtons = [];
    private RoundedButton? _eraserBtn;
    private RoundedButton? _clearBtn;

    /// <summary>DrawPanel thực sự nằm bên trong.</summary>
    public Drawing.DrawPanel DrawPanel { get; }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string StatusText
    {
        get => _lblStatus.Text;
        set => _lblStatus.Text = value;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string WordHint
    {
        get => _lblWord.Text;
        set => _lblWord.Text = value;
    }

    public GameCanvasPanel()
    {
        BackColor = Color.Transparent;
        MinimumSize = new Size(400, 350);

        DrawPanel = new Drawing.DrawPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            IsDrawer = true
        };

        // ── Header bar (trạng thái + từ khóa) ──
        _headerBar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 38,
            BackColor = Color.Transparent
        };

        _lblStatus = new Label
        {
            Text = "Nhóm 6 đang vẽ...",
            Font = ThemeColors.GetFont(9f, FontStyle.Bold),
            ForeColor = ThemeColors.TextWhite,
            BackColor = ThemeColors.PanelPink,
            AutoSize = false,
            Size = new Size(200, 30),
            Location = new Point(5, 4),
            TextAlign = ContentAlignment.MiddleCenter
        };

        _lblWord = new Label
        {
            Text = "_ _ _ _ _",
            Font = ThemeColors.GetFont(12f, FontStyle.Bold),
            ForeColor = ThemeColors.TextWhite,
            BackColor = Color.FromArgb(80, 0, 0, 0),
            AutoSize = false,
            Size = new Size(180, 30),
            Location = new Point(210, 4),
            TextAlign = ContentAlignment.MiddleCenter
        };

        _headerBar.Controls.Add(_lblStatus);
        _headerBar.Controls.Add(_lblWord);

        // ── Toolbar bên trái (màu sắc, tẩy, xóa) ──
        _toolStrip = new Panel
        {
            Dock = DockStyle.Left,
            Width = 45,
            BackColor = Color.Transparent
        };
        BuildToolStrip();

        // ── Canvas wrapper (bo góc) ──
        _canvasWrapper = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(2)
        };
        _canvasWrapper.Controls.Add(DrawPanel);

        // Assemble
        Controls.Add(_canvasWrapper);
        Controls.Add(_toolStrip);
        Controls.Add(_headerBar);

        // Resize header
        _headerBar.Resize += (_, _) =>
        {
            _lblStatus.Width = Math.Max(100, _headerBar.Width / 2 - 10);
            _lblWord.Location = new Point(_lblStatus.Right + 5, 4);
            _lblWord.Width = Math.Max(80, _headerBar.Width - _lblStatus.Width - 20);
        };
    }

    private void BuildToolStrip()
    {
        Color[] colors =
        [
            Color.Black, Color.Red, Color.Blue,
            Color.Green, Color.Gold, Color.Orange,
            Color.Purple, Color.DeepPink, Color.Brown,
            Color.Gray, Color.White
        ];

        int y = 5;
        int btnSize = 30;

        foreach (var color in colors)
        {
            var btn = new RoundedButton
            {
                Text = "",
                FillColor = color,
                HoverColor = ControlPaint.Light(color, 0.3f),
                Size = new Size(btnSize, btnSize),
                Location = new Point(6, y),
                CornerRadius = btnSize / 2f
            };
            Color capturedColor = color;
            btn.Click += (_, _) =>
            {
                DrawPanel.CurrentColor = capturedColor;
                DrawPanel.CurrentTool = DrawTool.Pen;
            };
            _toolStrip.Controls.Add(btn);
            _colorButtons.Add(btn);
            y += btnSize + 3;
        }

        // Eraser
        y += 5;
        _eraserBtn = new RoundedButton
        {
            Text = "🧽",
            FillColor = Color.FromArgb(230, 230, 230),
            HoverColor = Color.FromArgb(200, 200, 200),
            TextColor = Color.Black,
            Size = new Size(btnSize, btnSize),
            Location = new Point(6, y),
            CornerRadius = 8
        };
        _eraserBtn.Click += (_, _) => DrawPanel.CurrentTool = DrawTool.Eraser;
        _toolStrip.Controls.Add(_eraserBtn);

        // Clear (trash)
        y += btnSize + 5;
        _clearBtn = new RoundedButton
        {
            Text = "🗑",
            FillColor = Color.FromArgb(255, 100, 100),
            HoverColor = Color.FromArgb(255, 60, 60),
            TextColor = Color.White,
            Size = new Size(btnSize, btnSize),
            Location = new Point(6, y),
            CornerRadius = 8
        };
        _clearBtn.Click += (_, _) => DrawPanel.ClearCanvas();
        _toolStrip.Controls.Add(_clearBtn);
    }
}
