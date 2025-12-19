using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Common.Models;
using ECommerce.Application.Features.Payments.Commands.CreatePayment;
using ECommerce.Application.Features.Payments.Commands.UpdatePaymentStatus;
using ECommerce.Application.Features.Payments.Shared;
using ECommerce.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[ApiController]
[Route("api/payments")]
public class PaymentController(
    IPaymentServiceFactory paymentServiceFactory,
    IConfiguration configuration,
    IWebHostEnvironment env)
    : ApiControllerBase
{
    /// <summary>
    /// Tạo URL thanh toán cho đơn hàng
    /// </summary>
    [HttpPost("create")]
    [Authorize]
    public async Task<IActionResult> CreatePayment([FromBody] CreatePaymentRequest request)
    {
        var ipAddress = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault()
                        ?? HttpContext.Connection.RemoteIpAddress?.ToString()
                        ?? "127.0.0.1";

        var command = new CreatePaymentCommand
        {
            OrderId = request.OrderId,
            Provider = request.Provider,
            IpAddress = ipAddress
        };

        var result = await Mediator.Send(command);

        return Ok(ApiResponse<CreatePaymentResult>.Success(result, "Tạo link thanh toán thành công"));
    }

    /// <summary>
    /// VNPay IPN Callback - Được gọi bởi VNPay server
    /// </summary>
    [HttpGet("vnpay-ipn")]
    [AllowAnonymous]
    public async Task<IActionResult> VnPayIpn()
    {
        var ipnData = Request.Query.ToDictionary(x => x.Key, x => x.Value.ToString());
        var vnPayService = paymentServiceFactory.GetService(PaymentProvider.VnPay);

        var result = await vnPayService.ProcessIpnAsync(ipnData);

        if (result.IsValid)
        {
            await Mediator.Send(new UpdatePaymentStatusCommand
            {
                OrderId = result.OrderId,
                TransactionId = result.TransactionId,
                Status = result.IsSuccess ? PaymentStatus.Completed : PaymentStatus.Failed,
                BankCode = result.BankCode,
                ResponseCode = result.ResponseCode,
                ResponseMessage = result.Message
            });
        }

        // VNPay yêu cầu trả về đúng format
        var returnCode = result.IsValid ? "00" : "97";
        var returnMessage = result.IsValid ? "Confirm Success" : "Invalid signature";

        return Content($"{{\"RspCode\":\"{returnCode}\",\"Message\":\"{returnMessage}\"}}", "application/json");
    }

    /// <summary>
    /// VNPay Return URL - User được redirect về đây sau thanh toán
    /// </summary>
    /// <remarks>
    /// Lưu ý: Trong production, việc cập nhật trạng thái nên được thực hiện qua IPN.
    /// Tuy nhiên ở localhost/dev, IPN không hoạt động được nên cập nhật ở đây.
    /// </remarks>
    [HttpGet("vnpay-return")]
    [AllowAnonymous]
    public async Task<IActionResult> VnPayReturn()
    {
        var returnData = Request.Query.ToDictionary(x => x.Key, x => x.Value.ToString());

        var vnPayService = paymentServiceFactory.GetService(PaymentProvider.VnPay);
        var (isValid, orderId, isSuccess, message) = vnPayService.ProcessReturn(returnData);

        // Cập nhật trạng thái thanh toán và đơn hàng (chỉ dùng trong môi trường dev)
        if (env.IsDevelopment())
        {
            if (isValid)
            {
                await Mediator.Send(new UpdatePaymentStatusCommand
                {
                    OrderId = orderId,
                    TransactionId = returnData.GetValueOrDefault("vnp_TransactionNo", ""),
                    Status = isSuccess ? PaymentStatus.Completed : PaymentStatus.Failed,
                    BankCode = returnData.GetValueOrDefault("vnp_BankCode", ""),
                    ResponseCode = returnData.GetValueOrDefault("vnp_ResponseCode", ""),
                    ResponseMessage = message
                });
            }
        }

        // Redirect về frontend với kết quả
        // var frontendUrl = configuration["FrontendUrl"] ?? "http://localhost:3000";
        // var redirectUrl = $"{frontendUrl}/payment/result?orderId={result.OrderId}&success={result.IsSuccess}&message={Uri.EscapeDataString(result.Message)}";
        // return Redirect(redirectUrl);

        var statusColor = isSuccess ? "#d4edda" : "#f8d7da";
        var statusText = isSuccess ? "#155724" : "#721c24";
        var icon = isSuccess ? "SUCCESS" : "FAILED";

        var htmlContent = $@"
        <!DOCTYPE html>
        <html lang='vi'>
        <head>
            <meta charset='UTF-8'>
            <meta name='viewport' content='width=device-width, initial-scale=1.0'>
            <title>Kết quả thanh toán</title>
            <style>
                body {{ font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, Helvetica, Arial, sans-serif; background-color: #f7f9fc; display: flex; justify-content: center; align-items: center; height: 100vh; margin: 0; }}
                .card {{ background: white; padding: 40px; border-radius: 12px; box-shadow: 0 4px 12px rgba(0,0,0,0.1); width: 100%; max-width: 450px; text-align: center; }}
                .status {{ padding: 20px; border-radius: 8px; margin-bottom: 24px; background-color: {statusColor}; color: {statusText}; }}
                h1 {{ margin: 0; font-size: 24px; font-weight: 700; }}
                .info-row {{ display: flex; justify-content: space-between; padding: 12px 0; border-bottom: 1px solid #eee; font-size: 14px; }}
                .info-row:last-child {{ border-bottom: none; }}
                .label {{ color: #666; font-weight: 500; }}
                .value {{ font-weight: 600; color: #333; }}
                .env-badge {{ display: inline-block; padding: 4px 8px; background: #eee; border-radius: 4px; font-size: 11px; color: #666; margin-top: 20px; }}
            </style>
        </head>
        <body>
            <div class='card'>
                <div class='status'>
                    <h1>{icon}</h1>
                    <p style='margin-top: 8px; margin-bottom: 0;'>{message}</p>
                </div>
                
                <div class='info-container'>
                    <div class='info-row'>
                        <span class='label'>Mã đơn hàng</span>
                        <span class='value'>{orderId}</span>
                    </div>
                    <div class='info-row'>
                        <span class='label'>Mã giao dịch</span>
                        <span class='value'>{returnData.GetValueOrDefault("vnp_TransactionNo", "N/A")}</span>
                    </div>
                    <div class='info-row'>
                        <span class='label'>Ngân hàng</span>
                        <span class='value'>{returnData.GetValueOrDefault("vnp_BankCode", "N/A")}</span>
                    </div>
                     <div class='info-row'>
                        <span class='label'>Số tiền</span>
                        <span class='value'>{long.Parse(returnData.GetValueOrDefault("vnp_Amount", "0")) / 100:N0} VND</span>
                    </div>
                </div>

                <div class='env-badge'>
                    Môi trường: {(env.IsDevelopment() ? "DEVELOPMENT (Auto Update DB)" : "PRODUCTION (Wait for IPN)")}
                </div>
            </div>
        </body>
        </html>";

        return Content(htmlContent, "text/html");
    }

    /// <summary>
    /// MoMo IPN Callback - Được gọi bởi MoMo server
    /// </summary>
    [HttpPost("momo-ipn")]
    [AllowAnonymous]
    public async Task<IActionResult> MomoIpn()
    {
        using var reader = new StreamReader(Request.Body);
        var body = await reader.ReadToEndAsync();

        // Parse JSON body to dictionary
        var ipnData = System.Text.Json.JsonSerializer
                          .Deserialize<Dictionary<string, object>>(body)?
                          .ToDictionary(x => x.Key, x => x.Value.ToString() ?? "")
                      ?? new Dictionary<string, string>();
        var momoService = paymentServiceFactory.GetService(PaymentProvider.Momo);
        var result = await momoService.ProcessIpnAsync(ipnData);
        if (result.IsValid)
        {
            await Mediator.Send(new UpdatePaymentStatusCommand
            {
                OrderId = result.OrderId,
                TransactionId = result.TransactionId,
                Status = result.IsSuccess ? PaymentStatus.Completed : PaymentStatus.Failed,
                ResponseCode = result.ResponseCode,
                ResponseMessage = result.Message
            });
        }
        
        return Ok(new { resultCode = 0, message = "Success" });
    }

    /// <summary>
    /// MoMo Return URL - User được redirect về đây sau thanh toán
    /// </summary>
    [HttpGet("momo-return")]
    [AllowAnonymous]
    public IActionResult MomoReturn()
    {
        var returnData = Request.Query.ToDictionary(x => x.Key, x => x.Value.ToString());

        var momoService = paymentServiceFactory.GetService(PaymentProvider.Momo);
        var result = momoService.ProcessReturn(returnData);
        var frontendUrl = configuration["FrontendUrl"] ?? "http://localhost:3000";
        var redirectUrl = $"{frontendUrl}/payment/result?orderId={result.OrderId}&success={result.IsSuccess}&message={Uri.EscapeDataString(result.Message)}";

        return Redirect(redirectUrl);
    }
}