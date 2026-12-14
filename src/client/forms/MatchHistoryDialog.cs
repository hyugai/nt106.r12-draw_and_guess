using System.Net;
using contracts.auth;
using contracts.history;
using Draw___Guess.Networking;

namespace Draw___Guess.Home;

internal sealed class MatchHistoryDialog : Form
{
    private const int PageSize = 20;
    private readonly ServerApi _api;
    private readonly AuthResult _session;
    private readonly ListBox _matches = new() { Dock = DockStyle.Fill };
    private readonly Label _status = new() { Dock = DockStyle.Top, Height = 27 };
    private readonly Button _previous = new() { Text = "Trang trước", AutoSize = true };
    private readonly Button _next = new() { Text = "Trang sau", AutoSize = true };
    private readonly Button _refresh = new() { Text = "Làm mới", AutoSize = true };
    private readonly Button _details = new() { Text = "Chi tiết", AutoSize = true };
    private int _page = 1;
    private bool _busy;
    private bool _hasNext;

    private sealed record Entry(MatchSummary Match)
    {
        public override string ToString()
            => $"{Match.CompletedAt.LocalDateTime.ToString("dd'/'MM'/'yyyy HH:mm")}  ·  {Match.PlayerCount} người  ·  {Match.PersonalScore} điểm";
    }

    public bool SessionExpired { get; private set; }

    public MatchHistoryDialog(ServerApi api, AuthResult session)
    {
        _api = api;
        _session = session;
        Text = "Lịch sử trận đấu";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(550, 360);
        var actions = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 42, Padding = new Padding(6) };
        actions.Controls.AddRange([_previous, _next, _refresh, _details]);
        Controls.AddRange([_matches, _status, actions]);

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
                MessageBox.Show(this, scores, $"Kết quả · {match.CompletedAt.LocalDateTime.ToString("dd'/'MM'/'yyyy HH:mm")}");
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
