using System.ComponentModel;
using System.Reflection;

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
    
    public static List<string> GetAllPermissions()
    {
        var allPermissions = new List<string>();
        var nestedTypes = typeof(Permissions).GetNestedTypes();
        
        foreach (var type in nestedTypes)
        {
            var fields = type.GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy);
            allPermissions.AddRange(fields.Select(f => f.GetValue(null)?.ToString() ?? string.Empty));
        }
        return allPermissions;
    }
}