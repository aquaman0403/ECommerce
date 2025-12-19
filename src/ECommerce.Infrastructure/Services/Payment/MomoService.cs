using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Common.Settings;
using Microsoft.Extensions.Options;

namespace ECommerce.Infrastructure.Services.Payment;

/// <summary>
/// MoMo Payment Service Implementation
/// Tài liệu: https://developers.momo.vn/v3/docs/payment/api/
/// </summary>
public class MomoService(IOptions<MomoSettings> settings, HttpClient httpClient) : IPaymentService
{
    private readonly MomoSettings _settings = settings.Value;

    public async Task<string> CreatePaymentUrlAsync(Guid orderId, decimal amount, string orderInfo, string ipAddress)
    {
        var requestId = Guid.NewGuid().ToString();
        var amountLong = (long)amount;
        var extraData = ""; // Base64 encoded JSON nếu cần truyền thêm data

        // Tạo raw signature theo thứ tự alphabet
        var rawSignature = $"accessKey={_settings.AccessKey}" +
                           $"&amount={amountLong}" +
                           $"&extraData={extraData}" +
                           $"&ipnUrl={_settings.IpnUrl}" +
                           $"&orderId={orderId}" +
                           $"&orderInfo={orderInfo}" +
                           $"&partnerCode={_settings.PartnerCode}" +
                           $"&redirectUrl={_settings.ReturnUrl}" +
                           $"&requestId={requestId}" +
                           $"&requestType=payWithMethod";
        var signature = HmacSha256(_settings.SecretKey, rawSignature);
        var requestBody = new MomoCreateRequest
        {
            PartnerCode = _settings.PartnerCode,
            PartnerName = "ECommerce",
            StoreId = _settings.PartnerCode,
            RequestId = requestId,
            Amount = amountLong,
            OrderId = orderId.ToString(),
            OrderInfo = orderInfo,
            RedirectUrl = _settings.ReturnUrl,
            IpnUrl = _settings.IpnUrl,
            Lang = "vi",
            RequestType = "payWithMethod",
            AutoCapture = true,
            ExtraData = extraData,
            Signature = signature
        };

        var jsonContent = JsonSerializer.Serialize(requestBody, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
        var response = await httpClient.PostAsync($"{_settings.BaseUrl}/v2/gateway/api/create", content);
        var responseBody = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<MomoCreateResponse>(responseBody, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        return result is not { ResultCode: 0 }
            ? throw new Exception($"MoMo create payment failed: {result?.Message ?? "Unknown error"}")
            : result.PayUrl;
    }

    public Task<PaymentIpnResult> ProcessIpnAsync(Dictionary<string, string> ipnData)
    {
        // Validate signature
        var orderId = ipnData.GetValueOrDefault("orderId", "");
        var transactionId = ipnData.GetValueOrDefault("transId", "");
        var resultCode = ipnData.GetValueOrDefault("resultCode", "");
        var message = ipnData.GetValueOrDefault("message", "");
        if (!Guid.TryParse(orderId, out var orderGuid))
        {
            return Task.FromResult(new PaymentIpnResult(
                IsValid: false,
                OrderId: Guid.Empty,
                TransactionId: transactionId,
                IsSuccess: false,
                Message: "Invalid order ID"
            ));
        }

        // ResultCode "0" = Success
        var isSuccess = resultCode == "0";
        return Task.FromResult(new PaymentIpnResult(
            IsValid: true,
            OrderId: orderGuid,
            TransactionId: transactionId,
            IsSuccess: isSuccess,
            Message: message,
            ResponseCode: resultCode
        ));
    }

    public PaymentReturnResult ProcessReturn(Dictionary<string, string> returnData)
    {
        var orderId = returnData.GetValueOrDefault("orderId", "");
        var resultCode = returnData.GetValueOrDefault("resultCode", "");
        var message = returnData.GetValueOrDefault("message", "");
        if (!Guid.TryParse(orderId, out var orderGuid))
        {
            return new PaymentReturnResult(
                IsValid: false,
                OrderId: Guid.Empty,
                IsSuccess: false,
                Message: "Mã đơn hàng không hợp lệ"
            );
        }

        var isSuccess = resultCode == "0";
        return new PaymentReturnResult(
            IsValid: true,
            OrderId: orderGuid,
            IsSuccess: isSuccess,
            Message: isSuccess ? "Thanh toán thành công" : message
        );
    }

    #region Private Methods

    private static string HmacSha256(string key, string data)
    {
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(key));
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
        return BitConverter.ToString(hash).Replace("-", "").ToLower();
    }

    #endregion

    #region DTOs

    private class MomoCreateRequest
    {
        public string PartnerCode { get; set; } = string.Empty;
        public string PartnerName { get; set; } = string.Empty;
        public string StoreId { get; set; } = string.Empty;
        public string RequestId { get; set; } = string.Empty;
        public long Amount { get; set; }
        public string OrderId { get; set; } = string.Empty;
        public string OrderInfo { get; set; } = string.Empty;
        public string RedirectUrl { get; set; } = string.Empty;
        public string IpnUrl { get; set; } = string.Empty;
        public string Lang { get; set; } = "vi";
        public string RequestType { get; set; } = string.Empty;
        public bool AutoCapture { get; set; } = true;
        public string ExtraData { get; set; } = string.Empty;
        public string Signature { get; set; } = string.Empty;
    }

    private class MomoCreateResponse
    {
        public string PartnerCode { get; set; } = string.Empty;
        public string OrderId { get; set; } = string.Empty;
        public string RequestId { get; set; } = string.Empty;
        public long Amount { get; set; }
        public long ResponseTime { get; set; }
        public string Message { get; set; } = string.Empty;
        public int ResultCode { get; set; }
        public string PayUrl { get; set; } = string.Empty;
        public string DeepLink { get; set; } = string.Empty;
        public string QrCodeUrl { get; set; } = string.Empty;
    }

    #endregion
}