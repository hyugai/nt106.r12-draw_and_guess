using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Draw___Guess.Controls;

namespace Draw___Guess.GiaoDien;

/// <summary>
/// Màn hình Home – "READY TO DRAW?" 
/// Chứa nút Tạo phòng mới, ô nhập mã phòng + nút Tham gia.
/// Hiển thị trạng thái Online.
/// </summary>
public partial class HomeForm : Form
{
    /// <summary>Tên người dùng đã đăng nhập.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Username { get; set; } = "Player";

    /// <summary>Kích hoạt khi user muốn tạo phòng (mở Room Settings).</summary>
    public event EventHandler? CreateRoomRequested;

    /// <summary>Kích hoạt khi user nhấn Tham gia với mã phòng.</summary>
    public event EventHandler<string>? JoinRoomRequested;

    /// <summary>Kích hoạt khi user muốn đăng xuất.</summary>
    public event EventHandler? LogoutRequested;

    public HomeForm()
    {
        InitializeComponent();
        WireEvents();
    }

    private void WireEvents()
    {
        _btnLogout.Click += (_, _) => LogoutRequested?.Invoke(this, EventArgs.Empty);
        _btnCreateRoom.Click += BtnCreateRoom_Click;
        _btnJoinRoom.Click += BtnJoinRoom_Click;
        Resize += (_, _) => CenterPanel();
        CenterPanel();
    }

    private async void BtnCreateRoom_Click(object? sender, EventArgs e)
    {
        CreateRoomRequested?.Invoke(this, EventArgs.Empty);

        using var dlg = new RoomSettingsDialog();
        if (dlg.ShowDialog(this) == DialogResult.OK)
        {
            var gameForm = new GameForm
            {
                Username = Username,
                IsFreeDrawing = dlg.FreeDrawing
            };

            int port = 5000;
            // Khởi động server cục bộ cho host
            await gameForm.HostLocalServerAsync(port);
            // Kết nối vào local server
            await gameForm.ConnectToServerAsync("127.0.0.1", port, Username);

            // Gửi yêu cầu tạo phòng
            string roomName = $"Phòng của {Username}";
            gameForm.CreateRoom(roomName, dlg.MaxPlayers);

            gameForm.FormClosed += (_, _) => Show();
            Hide();
            gameForm.Show();
        }
    }

    private async void BtnJoinRoom_Click(object? sender, EventArgs e)
    {
        string input = _txtRoomCode.GetActualText().Trim();
        if (string.IsNullOrWhiteSpace(input))
        {
            MessageBox.Show("Vui lòng nhập mã phòng hoặc IP:Port.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        JoinRoomRequested?.Invoke(this, input);

        string host = "127.0.0.1";
        int port = 5000;
        string roomId = input;

        // Cho phép nhập định dạng IP:Port/RoomId hoặc IP:Port hoặc RoomId
        if (input.Contains(':'))
        {
            var parts = input.Split(':');
            host = parts[0].Trim();
            if (parts.Length > 1)
            {
                var portRoom = parts[1].Split('/', ' ');
                if (int.TryParse(portRoom[0].Trim(), out int p)) port = p;
                if (portRoom.Length > 1 && !string.IsNullOrWhiteSpace(portRoom[1]))
                    roomId = portRoom[1].Trim();
            }
        }

        var gameForm = new GameForm
        {
            Username = Username,
            RoomId = roomId,
            IsFreeDrawing = true
        };

        // Kết nối tới server và join phòng
        await gameForm.ConnectToServerAsync(host, port, Username);
        gameForm.JoinRoom(roomId);

        gameForm.FormClosed += (_, _) => Show();
        Hide();
        gameForm.Show();
    }

    private void CenterPanel()
    {
        if (_mainPanel == null) return;
        int headerH = _header?.Height ?? 90;
        int areaH = ClientSize.Height - headerH;
        _mainPanel.Location = new Point(
            (ClientSize.Width - _mainPanel.Width) / 2,
            headerH + (areaH - _mainPanel.Height) / 2
        );
    }
}
