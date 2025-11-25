namespace ECommerce.Domain.Entities;

public class SkuValue
{
    public Guid SkuId { get; set; }
    public Guid AttributeValueId { get; set; }

    public virtual Sku Sku { get; set; } = null!;
    public virtual AttributeValue AttributeValue { get; set; } = null!;
}