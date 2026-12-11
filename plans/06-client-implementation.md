# Phase 6 — Client implementation

## Step 27. Prepare client structure

The checkout provides a SignalR smoke client under `tools/smoke-client/`. Add the WinForms client under `src/client/` in this phase.

```text
src/client/
├── forms/history/
│   ├── GameOverForm.cs
│   ├── GameOverForm.Designer.cs
│   ├── HistoryForm.cs
│   └── HistoryForm.Designer.cs
├── networking/history-client.cs
└── session/
```
Reference public DTO contracts, not History implementation.

## Step 28. Implement HistoryClient

```csharp
using System.Net.Http.Headers;
using System.Net.Http.Json;
using contracts.history;
namespace client.networking;
internal sealed class HistoryClient(HttpClient httpClient, Func<string> getAccessToken)
{
    public async Task<IReadOnlyList<MatchSummary>> GetMatchesAsync(int page = 1,
        CancellationToken ct = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get,
            $"api/history/matches?page={page}&pageSize=20");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", getAccessToken());
        using var response = await httpClient.SendAsync(request, ct);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<List<MatchSummary>>(cancellationToken: ct) ?? [];
    }
    public async Task<MatchDetails?> GetMatchAsync(Guid matchId, CancellationToken ct = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, $"api/history/matches/{matchId}");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", getAccessToken());
        using var response = await httpClient.SendAsync(request, ct);
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound) return null;
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<MatchDetails>(cancellationToken: ct);
    }
}
```
Coordinate shared HttpClient, base URL and access-token storage with Hoàng Anh.

## Step 29. Design GameOverForm

```text
┌──────────────────────────────────────────┐
│                Game Over!                │
│           Alex wins with 520 pts         │
│ #1 Alex                         520 pts  │
│ #2 You                          450 pts  │
│ #3 Sam                          320 pts  │
│ #4 Chris                        210 pts  │
│ [ Return to lobby ]    [ View history ]  │
└──────────────────────────────────────────┘
```
Use Gameplay's GameOver SignalR event, not the database, for immediate results. History may still be processing.
```csharp
public sealed record GameOverDto(Guid MatchId, IReadOnlyList<MatchPlayerResult> Players);
```
Agree on event contract with Minh Nhật and Lâm Huy. Sort by final score, display ties unless Gameplay defines another rule.

## Step 30. Design HistoryForm

```text
┌────────────────────────────────────────────────┐
│ Match history                      [ Refresh ] │
│ Review your completed games                    │
│ Matches: 24   Best: 520   Average: 310           │
│ Date          Players    Score                 │
│ 06 Dec 2026       4        450      [Details]    │
│ 05 Dec 2026       6        520      [Details]    │
│ 04 Dec 2026       4        280      [Details]    │
│ [Previous]           Page 1            [Next]   │
└────────────────────────────────────────────────┘
```
Statistics are optional and require a separate aggregate API for accurate lifetime totals; do not calculate them from one page.

| Control | Purpose |
|---|---|
| DataGridView | History list |
| Label | Scores and status |
| Button | Refresh, Details, Next, Previous |
| Panel | Loading, error and empty states |
| TableLayoutPanel | Responsive layout |

Acceptance:
- [ ] Immediate GameOver results
- [ ] Correct rankings and scores
- [ ] Non-blocking history loading
- [ ] Meaningful empty state
- [ ] Network errors handled
- [ ] Pagination works
- [ ] Closing form cancels pending requests
- [ ] Return to lobby works
