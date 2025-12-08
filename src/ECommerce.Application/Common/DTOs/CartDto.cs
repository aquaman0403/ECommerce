namespace ECommerce.Application.Common.DTOs;

public class CartDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public List<CartItemDto> Items { get; set; } = [];
    
    // Tổng tiền giỏ hàng (Calculated)
    public decimal TotalPrice => Items.Sum(x => x.SubTotal);
    public int TotalItems => Items.Sum(x => x.Quantity);
}