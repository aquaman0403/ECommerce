namespace ECommerce.Domain.Entities;

public class SkuValue
{
    public int SkuId { get; set; }
    public int AttributeValueId { get; set; }

    public virtual Sku Sku { get; set; } = null!;
    public virtual AttributeValue AttributeValue { get; set; } = null!;
}