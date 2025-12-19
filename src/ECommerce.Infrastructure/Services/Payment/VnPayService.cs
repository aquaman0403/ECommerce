using System.Globalization;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Common.Settings;
using Microsoft.Extensions.Options;

namespace ECommerce.Infrastructure.Services.Payment;

/// <summary>
/// VNPay Payment Service Implementation
/// Optimized for .NET 8+ and Cross-Platform (Docker/Linux friendly)
/// </summary>
public class VnPayService(IOptions<VnPaySettings> settings) : IPaymentService
{
    private readonly VnPaySettings _settings = settings.Value;

    public Task<string> CreatePaymentUrlAsync(Guid orderId, decimal amount, string orderInfo, string ipAddress)
    {
        // 1. Lấy giờ Việt Nam (GMT+7)
        var timeNow = DateTime.UtcNow.AddHours(7); 
        
        var createDate = timeNow.ToString("yyyyMMddHHmmss");
        var expireDate = timeNow.AddMinutes(15).ToString("yyyyMMddHHmmss");
        
        // 2. Tính toán số tiền (VNPay yêu cầu nhân 100 và không có phần thập phân)
        var amountInVnd = (long)(Math.Round(amount, 0) * 100);
        var txnRef = orderId.ToString();

        // 3. Tạo danh sách tham số (SortedList để tự động sắp xếp theo Key)
        var vnpayData = new SortedList<string, string>(new VnPayCompare())
        {
            { "vnp_Version", _settings.Version },
            { "vnp_Command", "pay" },
            { "vnp_TmnCode", _settings.TmnCode },
            { "vnp_Amount", amountInVnd.ToString() },
            { "vnp_CreateDate", createDate },
            { "vnp_CurrCode", "VND" },
            { "vnp_IpAddr", ipAddress },
            { "vnp_Locale", "vn" },
            { "vnp_OrderInfo", orderInfo },
            { "vnp_OrderType", "other" },
            { "vnp_ReturnUrl", _settings.ReturnUrl },
            { "vnp_TxnRef", txnRef },
            { "vnp_ExpireDate", expireDate }
        };

        // 4. Build Query String & Signature
        var signData = new StringBuilder();
        var query = new StringBuilder();

        foreach (var kv in vnpayData)
        {
            if (string.IsNullOrEmpty(kv.Value)) continue;

            var encodedKey = WebUtility.UrlEncode(kv.Key);
            var encodedValue = WebUtility.UrlEncode(kv.Value);

            if (signData.Length > 0)
            {
                signData.Append('&');
                query.Append('&');
            }

            signData.Append(encodedKey + "=" + encodedValue);
            query.Append(encodedKey + "=" + encodedValue);
        }

        var vnpSecureHash = HmacSha512(_settings.HashSecret, signData.ToString());
        var paymentUrl = $"{_settings.BaseUrl}?{query}&vnp_SecureHash={vnpSecureHash}";

        return Task.FromResult(paymentUrl);
    }

    public Task<PaymentIpnResult> ProcessIpnAsync(Dictionary<string, string> ipnData)
    {
        // 1. Validate Signature
        if (!ValidateSignature(ipnData))
        {
            return Task.FromResult(new PaymentIpnResult(
                IsValid: false,
                OrderId: Guid.Empty,
                TransactionId: "",
                IsSuccess: false,
                Message: "Invalid signature"
            ));
        }

        // 2. Parse Data
        var txnRef = ipnData.GetValueOrDefault("vnp_TxnRef", "");
        var transactionId = ipnData.GetValueOrDefault("vnp_TransactionNo", "");
        var responseCode = ipnData.GetValueOrDefault("vnp_ResponseCode", "");
        var bankCode = ipnData.GetValueOrDefault("vnp_BankCode", "");

        if (!Guid.TryParse(txnRef, out var orderId))
        {
            return Task.FromResult(new PaymentIpnResult(
                IsValid: false,
                OrderId: Guid.Empty,
                TransactionId: transactionId,
                IsSuccess: false,
                Message: "Invalid order ID format"
            ));
        }

        // 3. Map Result
        // ResponseCode "00" = Success
        var isSuccess = responseCode == "00";
        var message = GetResponseMessage(responseCode);

        return Task.FromResult(new PaymentIpnResult(
            IsValid: true,
            OrderId: orderId,
            TransactionId: transactionId,
            IsSuccess: isSuccess,
            Message: message,
            BankCode: bankCode,
            ResponseCode: responseCode
        ));
    }

    public PaymentReturnResult ProcessReturn(Dictionary<string, string> returnData)
    {
        // 1. Validate Signature
        if (!ValidateSignature(returnData))
        {
            return new PaymentReturnResult(
                IsValid: false,
                OrderId: Guid.Empty,
                IsSuccess: false,
                Message: "Chữ ký không hợp lệ (Invalid Signature)"
            );
        }

        // 2. Parse Data
        var txnRef = returnData.GetValueOrDefault("vnp_TxnRef", "");
        var responseCode = returnData.GetValueOrDefault("vnp_ResponseCode", "");

        if (!Guid.TryParse(txnRef, out var orderId))
        {
            return new PaymentReturnResult(
                IsValid: false,
                OrderId: Guid.Empty,
                IsSuccess: false,
                Message: "Mã đơn hàng không hợp lệ"
            );
        }

        var isSuccess = responseCode == "00";
        var message = isSuccess ? "Thanh toán thành công" : GetResponseMessage(responseCode);

        return new PaymentReturnResult(
            IsValid: true,
            OrderId: orderId,
            IsSuccess: isSuccess,
            Message: message
        );
    }

    #region  Helper Methods

    private bool ValidateSignature(Dictionary<string, string> data)
    {
        if (!data.TryGetValue("vnp_SecureHash", out var vnpSecureHash) || string.IsNullOrEmpty(vnpSecureHash))
            return false;

        // Lấy tất cả các tham số bắt đầu bằng vnp_, trừ vnp_SecureHash và vnp_SecureHashType
        var sortedData = data
            .Where(kv => kv.Key.StartsWith("vnp_") &&
                         kv.Key != "vnp_SecureHash" &&
                         kv.Key != "vnp_SecureHashType" &&
                         !string.IsNullOrEmpty(kv.Value))
            .OrderBy(kv => kv.Key, new VnPayCompare())
            .ToList();

        var signData = new StringBuilder();
        foreach (var kv in sortedData)
        {
            if (signData.Length > 0) signData.Append('&');
            signData.Append(WebUtility.UrlEncode(kv.Key) + "=" + WebUtility.UrlEncode(kv.Value));
        }

        var rawData = signData.ToString();
        var computedHash = HmacSha512(_settings.HashSecret, rawData);

        return vnpSecureHash.Equals(computedHash, StringComparison.OrdinalIgnoreCase);
    }

    private static string HmacSha512(string key, string data)
    {
        using var hmac = new HMACSHA512(Encoding.UTF8.GetBytes(key));
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
        return BitConverter.ToString(hash).Replace("-", "").ToLower();
    }

    private static string GetResponseMessage(string responseCode)
    {
        return responseCode switch
        {
            "00" => "Giao dịch thành công",
            "07" => "Trừ tiền thành công. Giao dịch bị nghi ngờ (liên quan tới lừa đảo, giao dịch bất thường).",
            "09" => "Giao dịch không thành công do: Thẻ/Tài khoản chưa đăng ký dịch vụ InternetBanking.",
            "10" => "Giao dịch không thành công do: Khách hàng xác thực thông tin thẻ/tài khoản không đúng quá 3 lần",
            "11" => "Giao dịch không thành công do: Đã hết hạn chờ thanh toán. Xin quý khách vui lòng thực hiện lại.",
            "12" => "Giao dịch không thành công do: Thẻ/Tài khoản của khách hàng bị khóa.",
            "13" => "Giao dịch không thành công do: Quý khách nhập sai mật khẩu xác thực giao dịch (OTP).",
            "24" => "Giao dịch không thành công do: Khách hàng hủy giao dịch",
            "51" => "Giao dịch không thành công do: Tài khoản không đủ số dư.",
            "65" => "Giao dịch không thành công do: Tài khoản đã vượt quá hạn mức giao dịch trong ngày.",
            "75" => "Ngân hàng thanh toán đang bảo trì.",
            "79" => "Giao dịch không thành công do: Nhập sai mật khẩu thanh toán quá số lần quy định.",
            "99" => "Lỗi không xác định từ cổng thanh toán.",
            _ => $"Lỗi không xác định: {responseCode}"
        };
    }

    #endregion
}

/// <summary>
/// Comparer riêng của VNPay (so sánh chuỗi theo kiểu dữ liệu byte)
/// </summary>
public class VnPayCompare : IComparer<string>
{
    public int Compare(string? x, string? y)
    {
        if (x == y) return 0;
        if (x == null) return -1;
        if (y == null) return 1;
        
        var vnpCompare = CompareInfo.GetCompareInfo("en-US");
        return vnpCompare.Compare(x, y, CompareOptions.Ordinal);
    }
}