namespace ECommerce.Application.Common.Settings;

public class MailSettings
{
    public string Mail { get; set; } = string.Empty; // Địa chỉ email gửi đi
    public string DisplayName { get; set; } = string.Empty; // Tên hiển thị khi gửi
    public string Password { get; set; }  = string.Empty; // Mật khẩu mail khi gửi (hoặc App Password nếu dùng gmail)
    public string Host { get; set; } = string.Empty; // SMTP Host
    public int Port { get; set; } // SMTP Port
}