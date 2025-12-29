using System.ComponentModel;

namespace ECommerce.Domain.Common;

public static class Permissions
{
    public const string ClaimType = "Permission";
    
    [Description("Quyền hạn Quản trị")]
    public static class Administration
    {
        [Description("Xem Người dùng")] public const string ViewUsers = "Permissions.Administration.ViewUsers";
        [Description("Quản lý Người dùng")] public const string ManageUsers = "Permissions.Administration.ManageUsers";
        [Description("Xem Vai trò")] public const string ViewRoles = "Permissions.Administration.ViewRoles";
        [Description("Quản lý Vai trò")] public const string ManageRoles = "Permissions.Administration.ManageRoles";
    }

    [Description("Quyền hạn Sản phẩm")]
    public static class Products
    {
        [Description("Xem Sản phẩm")] public const string View = "Permissions.Products.View";
        [Description("Tạo Sản phẩm")] public const string Create = "Permissions.Products.Create";
        [Description("Sửa Sản phẩm")] public const string Edit = "Permissions.Products.Edit";
        [Description("Xóa Sản phẩm")] public const string Delete = "Permissions.Products.Delete";
    }

    [Description("Quyền hạn Đơn hàng")]
    public static class Orders
    {
        [Description("Xem tất cả Đơn hàng")] public const string ViewAll = "Permissions.Orders.ViewAll";
        [Description("Cập nhật trạng thái")] public const string EditStatus = "Permissions.Orders.EditStatus";
    }
    
    [Description("Quyền hạn Mã giảm giá")]
    public static class Coupons
    {
        [Description("Xem Mã giảm giá")] public const string View = "Permissions.Coupons.View";
        [Description("Tạo Mã giảm giá")] public const string Create = "Permissions.Coupons.Create";
        [Description("Sửa Mã giảm giá")] public const string Edit = "Permissions.Coupons.Edit";
        [Description("Xóa Mã giảm giá")] public const string Delete = "Permissions.Coupons.Delete";
    }
    
    public static class Reviews
    {
        public const string View = "Permissions.Reviews.View";
        public const string Approve = "Permissions.Reviews.Approve";
        public const string Reply = "Permissions.Reviews.Reply";
        public const string Delete = "Permissions.Reviews.Delete";
    }
}