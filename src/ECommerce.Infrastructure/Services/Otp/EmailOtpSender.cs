using ECommerce.Application.Common.Interfaces.Otp;
using ECommerce.Application.Common.Settings;
using ECommerce.Domain.Enums;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;

namespace ECommerce.Infrastructure.Services.Otp;

/// <summary>
/// Gửi OTP qua email sử dụng MailKit
/// </summary>
public class EmailOtpSender : IOtpSender
{
    private readonly MailSettings _mailSettings;
    private readonly OtpSettings _otpSettings;
    private readonly ILogger<EmailOtpSender> _logger;

    public EmailOtpSender(
        IOptions<MailSettings> mailSettings,
        IOptions<OtpSettings> otpSettings,
        ILogger<EmailOtpSender> logger)
    {
        _mailSettings = mailSettings.Value;
        _otpSettings = otpSettings.Value;
        _logger = logger;
    }

    public async Task<bool> SendAsync(string to, string otp, int expiresInSeconds, OtpType type)
    {
        try
        {
            var (subject, body) = GetEmailContent(otp, expiresInSeconds, type);
            
            var email = new MimeMessage();
            email.Sender = MailboxAddress.Parse(_mailSettings.Mail);
            email.From.Add(new MailboxAddress(_mailSettings.DisplayName, _mailSettings.Mail));
            email.To.Add(MailboxAddress.Parse(to));
            email.Subject = subject;

            var builder = new BodyBuilder { HtmlBody = body };
            email.Body = builder.ToMessageBody();

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(_mailSettings.Host, _mailSettings.Port, SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync(_mailSettings.Mail, _mailSettings.Password);
            await smtp.SendAsync(email);
            await smtp.DisconnectAsync(true);

            _logger.LogInformation("OTP email sent successfully to {ToEmail} for {Type}", to, type);
            return true;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error sending OTP email to {ToEmail}", to);
            throw;
        }
    }

    private static (string Subject, string Body) GetEmailContent(string otp, int expiresInSeconds, OtpType type)
    {
        var expiresInMinutes = expiresInSeconds / 60;
        var (title, description) = type switch
        {
            OtpType.Register => ("Xác thực tài khoản", "Mã OTP để kích hoạt tài khoản"),
            OtpType.ResetPassword => ("Đặt lại mật khẩu", "Mã OTP để đặt lại mật khẩu"),
            OtpType.ChangeEmail => ("Thay đổi email", "Mã OTP để xác nhận thay đổi email"),
            OtpType.TwoFactorAuth => ("Xác thực 2 bước", "Mã OTP xác thực đăng nhập"),
            _ => ("Mã xác thực OTP", "Mã OTP của bạn")
        };

        var subject = $"{title} - ECommerce";
        var body = $"""
            <div style="font-family: 'Segoe UI', Roboto, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px;">
                <div style="text-align: center; margin-bottom: 30px;">
                    <h1 style="color: #1a73e8; margin: 0;">{title}</h1>
                </div>
                
                <p style="font-size: 16px; color: #333;">Chào bạn,</p>
                
                <p style="font-size: 16px; color: #333;">
                    {description} <strong>ECommerce</strong> của bạn là:
                </p>
                
                <div style="
                    text-align: center; 
                    background: linear-gradient(135deg, #f5f7ff 0%, #e8ecff 100%);
                    border: 2px solid #d0d7ff; 
                    border-radius: 12px; 
                    padding: 24px; 
                    margin: 24px 0;
                ">
                    <h2 style="
                        color: #1a73e8; 
                        font-size: 36px; 
                        letter-spacing: 8px; 
                        margin: 0;
                        font-weight: 700;
                    ">
                        {otp}
                    </h2>
                </div>
                
                <div style="
                    background-color: #fff3cd;
                    border: 1px solid #ffc107;
                    border-radius: 8px;
                    padding: 12px 16px;
                    margin: 20px 0;
                ">
                    <p style="margin: 0; color: #856404; font-size: 14px;">
                        ⏱️ <strong>Lưu ý:</strong> Mã này sẽ hết hạn sau <strong>{expiresInMinutes} phút</strong>.
                    </p>
                </div>
                
                <p style="font-size: 15px; color: #555;">
                    Nếu bạn không yêu cầu mã này, vui lòng bỏ qua email này. 
                    Không chia sẻ mã OTP với bất kỳ ai.
                </p>
                
                <hr style="border: none; border-top: 1px solid #eee; margin: 30px 0;"/>
                
                <p style="font-size: 14px; color: #333;">
                    Trân trọng,<br/>
                    <strong>Đội ngũ ECommerce</strong>
                </p>
                
                <p style="font-size: 12px; color: #999; text-align: center; margin-top: 30px;">
                    Đây là email tự động, vui lòng không trả lời lại.
                </p>
            </div>
            """;

        return (subject, body);
    }
}
