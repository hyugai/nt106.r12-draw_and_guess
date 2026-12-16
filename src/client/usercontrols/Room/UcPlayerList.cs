using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Draw___Guess.Controls;
using Draw___Guess.Services;

namespace Draw___Guess.Room;

[ToolboxItem(true)]
public partial class UcPlayerList : UserControl
{
    private int _maxPlayers = 8;

    public UcPlayerList()
    {
        InitializeComponent();
        Draw___Guess.Theme.FontLoader.ApplyFont(this);
        DoubleBuffered = true;

        pnlCards.Resize += (s, e) => ResizeCards();

        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
        {
            SetPlayers(
            [
                new PlayerInfo { Name = "Nhóm 6", AvatarIndex = 5, IsDrawing = true, IsSelf = true, Score = 120 },
                new PlayerInfo { Name = "Người chơi 1", AvatarIndex = 0, IsDrawing = false, Score = 80, HasGuessed = true },
                new PlayerInfo { Name = "Người chơi 2", AvatarIndex = 3, IsDrawing = false, Score = 45 }
            ], showScores: false);
        }
    }

    [Category("DrawGuess"), DefaultValue(8)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int MaxPlayers
    {
        get => _maxPlayers;
        set
        {
            _maxPlayers = Math.Max(3, value);
            UpdateHeader(pnlCards.Controls.Count);
        }
    }

    public void SetPlayers(IReadOnlyList<PlayerInfo> players, bool showScores)
    {
        if (InvokeRequired)
        {
            BeginInvoke(() => SetPlayers(players, showScores));
            return;
        }

        pnlCards.SuspendLayout();
        pnlCards.Controls.Clear();

        int cardW = Math.Max(120, pnlCards.ClientSize.Width - 10);
        foreach (var p in players)
        {
            var card = new PlayerCard
            {
                PlayerName = p.Name,
                AvatarIndex = p.AvatarIndex,
                AvatarBgColor = p.AvatarBgColor,
                IsDrawing = p.IsDrawing,
                IsSelf = p.IsSelf,
                IsHost = p.IsHost,
                Score = p.Score,
                HasGuessed = p.HasGuessed,
                ShowScore = showScores,
                Width = cardW,
                Height = showScores ? 54 : 46,
                Margin = new Padding(2, 3, 2, 3)
            };
            pnlCards.Controls.Add(card);
        }

        UpdateHeader(players.Count);
        pnlCards.ResumeLayout();
    }

    private void UpdateHeader(int count)
    {
        lblHeader.Text = $"Người chơi ({count}/{_maxPlayers})";
    }

    private void ResizeCards()
    {
        int cardW = Math.Max(120, pnlCards.ClientSize.Width - 10);
        foreach (Control c in pnlCards.Controls)
        {
            c.Width = cardW;
        }
    }
}
