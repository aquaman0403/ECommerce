namespace ECommerce.Domain.Enums;

public enum CouponType
{
    Public = 0,         // Công khai - ai cũng dùng được
    UserSpecific = 1,   // Mã riêng cho từng user
    FirstTimeBuyer = 2, // Chỉ dành cho khách hàng mua lần đầu
}