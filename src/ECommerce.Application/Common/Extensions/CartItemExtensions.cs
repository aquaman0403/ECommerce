using ECommerce.Domain.Entities;

namespace ECommerce.Application.Common.Extensions;

public static class CartItemExtensions
{
    public static string GetAttributesDescription(this CartItem item)
    {
        if (item.Sku?.SkuValues == null || item.Sku.SkuValues.Count == 0)
        {
            return string.Empty;
        }

        var attributesList = item.Sku.SkuValues
            .OrderBy(sv => sv.AttributeValue.Attribute.DisplayOrder)
            .Select(sv => $"{sv.AttributeValue.Attribute.Label}: {sv.AttributeValue.Value}");

        return string.Join(", ", attributesList);
    }
}