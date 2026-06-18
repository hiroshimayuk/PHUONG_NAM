using PhuongNamCRM.Domain.Enums;

namespace PhuongNamCRM.Domain.Entities;

public class Transaction
{
    public int TransactionId { get; set; }
    public int PropertyId { get; set; }
    public int CustomerId { get; set; }
    public int SalesUserId { get; set; }
    
    // Hỗ trợ chia hoa hồng (Co-Sales)
    public int? CoSalesUserId { get; set; }
    public decimal? CoSalesSplitPercentage { get; set; } // vd: 0.5 = 50%

    public decimal AgreedPrice { get; set; }
    public int? DiscountPolicyId { get; set; }
    public decimal DiscountAmount { get; set; } = 0;
    public decimal FinalPrice => AgreedPrice - DiscountAmount;

    public TransactionStatus Status { get; set; } = TransactionStatus.Draft;
    public int? ApprovedByUserId { get; set; }
    public DateTime? ApprovedAt { get; set; }

    public string? Notes { get; set; }
    public string? ContractNumber { get; set; }
    public string? ContractUrl { get; set; }
    public DateTime? SignedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public Property Property { get; set; } = null!;
    public Customer Customer { get; set; } = null!;
    public User SalesUser { get; set; } = null!;
    public User? ApprovedByUser { get; set; }
    public DiscountPolicy? DiscountPolicy { get; set; }
    public ICollection<PaymentSchedule> PaymentSchedules { get; set; } = [];
    public ICollection<Commission> Commissions { get; set; } = [];
}

public class PaymentSchedule
{
    public int ScheduleId { get; set; }
    public int TransactionId { get; set; }
    public int InstallmentNo { get; set; }
    public string? Description { get; set; }
    public decimal? Percentage { get; set; }
    public decimal Amount { get; set; }
    public DateOnly DueDate { get; set; }
    public string PaymentMethod { get; set; } = "TRANSFER";
    public decimal PaidAmount { get; set; } = 0;
    public DateTime? PaidAt { get; set; }
    public string Status { get; set; } = "PENDING";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Transaction Transaction { get; set; } = null!;
}

public class DiscountPolicy
{
    public int PolicyId { get; set; }
    public string PolicyName { get; set; } = string.Empty;
    public string DiscountType { get; set; } = "PERCENT";
    public decimal DiscountValue { get; set; }
    public string? Condition { get; set; }
    public DateOnly? ValidFrom { get; set; }
    public DateOnly? ValidTo { get; set; }
    public bool IsActive { get; set; } = true;
}

public class Commission
{
    public int CommissionId { get; set; }
    public int TransactionId { get; set; }
    public int SalesUserId { get; set; }
    public decimal CommissionRate { get; set; }
    public decimal CommissionAmount { get; set; }
    public string Status { get; set; } = "PENDING";
    public DateTime? PaidAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Transaction Transaction { get; set; } = null!;
    public User SalesUser { get; set; } = null!;
}

/// <summary>
/// Quy tắc hoa hồng theo loại BĐS.
/// PropertyTypeId = null → tỷ lệ mặc định (fallback cho mọi loại chưa có rule riêng).
/// </summary>
public class CommissionRule
{
    public int RuleId { get; set; }
    public int? PropertyTypeId { get; set; }       // null = default rate
    public string RuleName { get; set; } = string.Empty;
    public decimal Rate { get; set; }              // 0.02 = 2%
    public decimal MinTransactionValue { get; set; } = 0; // Để tính lũy tiến (vd: GD > 10 tỷ thì Rate cao hơn)
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public PropertyType? PropertyType { get; set; }
}
