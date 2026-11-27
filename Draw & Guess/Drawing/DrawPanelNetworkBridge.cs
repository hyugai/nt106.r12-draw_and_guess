using Draw___Guess.Game;
using Draw___Guess.Models;
using Draw___Guess.Network;

namespace Draw___Guess.Drawing;

/// <summary>Connects DrawPanel events to network packets and applies incoming drawing packets safely on the UI thread.</summary>
public sealed class DrawPanelNetworkBridge : IDisposable
{
    private readonly DrawPanel _panel;
    private readonly NetworkClient _client;
    private readonly Func<string> _roomId;
    private readonly Func<string> _senderId;

    public DrawPanelNetworkBridge(DrawPanel panel, NetworkClient client, Func<string> roomId, Func<string> senderId)
    {
        _panel = panel ?? throw new ArgumentNullException(nameof(panel));
        _client = client ?? throw new ArgumentNullException(nameof(client));
        _roomId = roomId ?? throw new ArgumentNullException(nameof(roomId));
        _senderId = senderId ?? throw new ArgumentNullException(nameof(senderId));
        _panel.OnStrokeDrawn += SendStroke;
        _panel.OnClearRequested += SendClear;
        _panel.OnFillRequested += SendFill;
        _client.OnPacketReceived += ReceivePacket;
    }

    private void SendStroke(DrawStrokePayload payload) => Send(PacketType.DrawStroke, payload);
    private void SendClear() => Send(PacketType.DrawClear, new { });
    private void SendFill(DrawFillPayload payload) => Send(PacketType.DrawFill, payload);
    private void Send(PacketType type, object payload) => _ = _client.SendAsync(new Packet { Type = type, RoomId = _roomId(), SenderId = _senderId(), Timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(), Payload = PayloadCodec.ToJson(payload) });

    private void ReceivePacket(Packet packet)
    {
        if (packet.Type is not (PacketType.DrawStroke or PacketType.DrawClear or PacketType.DrawFill)) return;
        void Apply()
        {
            switch (packet.Type)
            {
                case PacketType.DrawStroke: _panel.ApplyRemoteStroke(PayloadCodec.FromJson<DrawStrokePayload>(packet.Payload)); break;
                case PacketType.DrawClear: _panel.ApplyRemoteClear(); break;
                case PacketType.DrawFill: _panel.ApplyRemoteFill(PayloadCodec.FromJson<DrawFillPayload>(packet.Payload)); break;
            }
        }
        if (_panel.IsHandleCreated && _panel.InvokeRequired) _panel.BeginInvoke(Apply); else Apply();
    }

    public void Dispose()
    {
        _panel.OnStrokeDrawn -= SendStroke;
        _panel.OnClearRequested -= SendClear;
        _panel.OnFillRequested -= SendFill;
        _client.OnPacketReceived -= ReceivePacket;
    }
}
