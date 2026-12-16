using System.Net;
using contracts.auth;
using contracts.history;
using Draw___Guess.Controls;
using Draw___Guess.Networking;
using Draw___Guess.Theme;
using ThemePalette = Draw___Guess.Theme.Theme;

namespace Draw___Guess.Home;

internal sealed class MatchHistoryDialog : Form
{
    private const int PageSize = 20;
    private readonly ServerApi _api;
    private readonly AuthResult _session;
    private readonly ListBox _matches = new();
    private readonly Label _status = new()
    {
        Dock = DockStyle.Top,
        Height = 26,
        ForeColor = ThemePalette.Ink,
        TextAlign = ContentAlignment.MiddleLeft
    };
    private readonly RoundedButton _previous = ThemePalette.CreateSecondaryButton("Trang trước", 118);
    private readonly RoundedButton _next = ThemePalette.CreateSecondaryButton("Trang sau", 110);
    private readonly RoundedButton _refresh = ThemePalette.CreateAccentButton("Làm mới", 108);
    private readonly RoundedButton _details = ThemePalette.CreatePrimaryButton("Chi tiết", 108);
    private int _page = 1;
    private bool _busy;
    private bool _hasNext;

    private sealed record Entry(MatchSummary Match)
    {
        public override string ToString()
            => $"{Match.CompletedAt.LocalDateTime:g}  ·  {Match.PlayerCount} người  ·  {Match.PersonalScore} điểm";
    }

    public bool SessionExpired { get; private set; }

    public MatchHistoryDialog(ServerApi api, AuthResult session)
    {
        _api = api;
        _session = session;
        Text = "Lịch sử trận đấu";
        Icon = ThemePalette.AppIcon;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(600, 420);
        MinimumSize = new Size(520, 350);
        BackColor = ThemePalette.Bg;
        Padding = new Padding(14);

        ThemePalette.StyleOwnerDrawListBox(_matches);

        var card = ThemePalette.CreateCard(ThemePalette.Lavender, 22, new Padding(16, 12, 16, 12));
        var title = new Label
        {
            Text = "LỊCH SỬ TRẬN ĐẤU",
            Dock = DockStyle.Top,
            Height = 32,
            ForeColor = ThemePalette.Ink,
            Font = FontLoader.GetFont(14f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        };
        var listCard = ThemePalette.CreateCard(Color.White, 14, new Padding(8));
        listCard.BorderWidth = 1.5f;
        listCard.Controls.Add(_matches);

        var actions = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 48,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 8, 0, 0)
        };
        actions.Controls.AddRange([_previous, _next, _refresh, _details]);

        card.Controls.Add(listCard);
        card.Controls.Add(_status);
        card.Controls.Add(title);
        card.Controls.Add(actions);
        Controls.Add(card);
        FontLoader.ApplyFont(this);

        _previous.Click += async (_, _) => await LoadPageAsync(_page - 1);
        _next.Click += async (_, _) => await LoadPageAsync(_page + 1);
        _refresh.Click += async (_, _) => await LoadPageAsync(_page);
        _details.Click += async (_, _) => await ShowDetailsAsync();
        _matches.DoubleClick += async (_, _) => await ShowDetailsAsync();
        _matches.SelectedIndexChanged += (_, _) => UpdateActions();
        UpdateActions();
    }

    protected override async void OnShown(EventArgs e)
    {
        base.OnShown(e);
        await LoadPageAsync(1);
    }

    private async Task LoadPageAsync(int page)
    {
        if (_busy || page < 1)
            return;
        _busy = true;
        UpdateActions();
        try
        {
            var matches = await _api.GetMatchesAsync(_session, page, PageSize);
            if (IsDisposed)
                return;
            _page = page;
            _hasNext = matches.Length == PageSize;
            _matches.Items.Clear();
            _matches.Items.AddRange(matches.Select(match => new Entry(match)).ToArray());
            _status.Text = matches.Length == 0 ? "Chưa có trận đấu trên trang này." : $"Trang {_page}";
        }
        catch (Exception exception) { ShowError(exception); }
        finally
        {
            _busy = false;
            if (!IsDisposed)
                UpdateActions();
        }
    }

    private async Task ShowDetailsAsync()
    {
        if (_busy || _matches.SelectedItem is not Entry entry)
            return;
        _busy = true;
        UpdateActions();
        try
        {
            var match = await _api.GetMatchAsync(_session, entry.Match.MatchId);
            if (!IsDisposed)
            {
                var scores = string.Join(Environment.NewLine,
                    match.Players.Select(player => $"{player.Username}: {player.FinalScore} điểm"));
                MessageBox.Show(this, scores, $"Kết quả · {match.CompletedAt.LocalDateTime:g}");
            }
        }
        catch (Exception exception) { ShowError(exception); }
        finally
        {
            _busy = false;
            if (!IsDisposed)
                UpdateActions();
        }
    }

    private void ShowError(Exception exception)
    {
        if (IsDisposed)
            return;
        if (exception is ServerRequestException { Status: HttpStatusCode.Unauthorized })
        {
            SessionExpired = true;
            Close();
            return;
        }
        _status.Text = ServerRequestException.Describe(exception);
    }

    private void UpdateActions()
    {
        _previous.Enabled = !_busy && _page > 1;
        _next.Enabled = !_busy && _hasNext;
        _refresh.Enabled = !_busy;
        _details.Enabled = !_busy && _matches.SelectedItem is Entry;
    }
}
