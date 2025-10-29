using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Common.Settings;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;

namespace ECommerce.Infrastructure.Services;

public class EmailService(IOptions<MailSettings> mailSettingsOptions, ILogger<EmailService> logger)
    : IEmailService
{
    private readonly MailSettings _mailSettings = mailSettingsOptions.Value;

    public async Task SendOtpEmailAsync(string toEmail, string otpCode)
    {
        const string subject = "Mã xác thực OTP của bạn";
        var body = $"""
                        <p style="font-family: Roboto, sans-serif; font-size: 16px; color: #333;">
                            Chào bạn,
                        </p>
                        <p style="font-family: Roboto, sans-serif; font-size: 16px; color: #333;">
                            Mã OTP để kích hoạt tài khoản <strong>ECommerce</strong> của bạn là:
                        </p>
                        <div style="
                            text-align: center; 
                            background-color: #f5f7ff; 
                            border: 1px solid #d0d7ff; 
                            border-radius: 8px; 
                            padding: 16px; 
                            margin: 20px 0;
                        ">
                            <h2 style="color: #1a73e8; font-size: 32px; letter-spacing: 4px; margin: 0;">
                                {otpCode}
                            </h2>
                        </div>
                        <p style="font-family: Roboto, sans-serif; font-size: 15px; color: #555;">
                            <strong>Lưu ý:</strong> Mã này sẽ hết hạn sau <strong>10 phút</strong>.
                        </p>
                        <p style="font-family: Roboto, sans-serif; font-size: 15px; color: #555;">
                            Nếu bạn không yêu cầu mã này, vui lòng bỏ qua email này.
                        </p>
                        <p style="font-family: Roboto, sans-serif; font-size: 16px; color: #333;">
                            Trân trọng,<br/>
                            <strong>Đội ngũ ECommerce</strong>
                        </p>
                        <hr style="border: none; border-top: 1px solid #eee; margin: 24px 0;"/>
                        <p style="font-family: Roboto, sans-serif; font-size: 13px; color: #999; text-align: center;">
                            Đây là email tự động, vui lòng không trả lời lại.
                        </p>
                    """;
        await SendEmailAsync(toEmail, subject, body);
    }

    public async Task SendEmailAsync(string toEmail, string subject, string body)
    {
        try
        {
            var email = new MimeMessage();
            email.Sender = MailboxAddress.Parse(_mailSettings.Mail);
            email.From.Add(new MailboxAddress(_mailSettings.DisplayName, _mailSettings.Mail));
            email.To.Add(MailboxAddress.Parse(toEmail));
            email.Subject = subject;

            var builder = new BodyBuilder { HtmlBody = body };
            email.Body = builder.ToMessageBody();

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(_mailSettings.Host, _mailSettings.Port, SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync(_mailSettings.Mail, _mailSettings.Password);
            await smtp.SendAsync(email);
            await smtp.DisconnectAsync(true);

            logger.LogInformation("Email sent successfully to {ToEmail}", toEmail);
        }
        catch (Exception e)
        {
            logger.LogError(e, "Lỗi khi gửi email đến {ToEmail}", toEmail);
            throw;
        }
    }
}