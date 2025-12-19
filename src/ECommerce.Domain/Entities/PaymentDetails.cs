using ECommerce.Domain.Common;
using ECommerce.Domain.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ECommerce.Domain.Entities;

public class PaymentDetails : AuditableEntity<Guid>
{
    public Guid OrderId { get; set; }
    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }
    [Required]
    [MaxLength(128)]
    public string Provider { get; set; } = string.Empty;
    [Required]
    [MaxLength(128)]
    public string PaymentMethod { get; set; } = string.Empty;
    [MaxLength(256)]
    public string? TransactionId { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    
    [MaxLength(32)]
    public string? BankCode { get; set; }
    
    [MaxLength(32)]
    public string? ResponseCode { get; set; }
    
    [MaxLength(256)]
    public string? ResponseMessage { get; set; }
    
    public DateTime? PaymentTime { get; set; }
    public virtual Order Order { get; set; } = null!;
}