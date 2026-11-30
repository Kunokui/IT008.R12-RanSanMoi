namespace SnakeGame.Network;

/// <summary>
/// Một kết nối gửi/nhận <see cref="LanMessage"/>. Bản thật là <see cref="LineConnection"/> (TCP);
/// unit test dùng bản giả trong bộ nhớ để kiểm tra <see cref="LanSession"/> mà không cần mạng.
/// </summary>
public interface ILanConnection : IDisposable
{
    /// <summary>Còn kết nối không.</summary>
    bool IsConnected { get; }

    /// <summary>Gửi một thông điệp. Trả về false nếu kết nối đã đóng.</summary>
    bool Send(LanMessage message);

    /// <summary>Lấy hết thông điệp đang chờ theo thứ tự nhận, không chờ.</summary>
    List<LanMessage> ReceiveAll();

    /// <summary>Đóng kết nối.</summary>
    void Close();
}
