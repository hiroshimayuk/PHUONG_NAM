using PhuongNamCRM.Domain.Enums;

namespace PhuongNamCRM.Domain.Entities;

public class Customer
{
    public int CustomerId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? IdentityNumber { get; set; }  // Encrypted CCCD
    public DateOnly? DateOfBirth { get; set; }
    public string? Address { get; set; }
    public string? TaxCode { get; set; }

    public LeadStatus LeadStatus { get; set; } = LeadStatus.New;
    public int? LeadSourceId { get; set; }
    public int? AssignedSalesId { get; set; }
    public CustomerPriority Priority { get; set; } = CustomerPriority.Warm;

    public decimal? BudgetMin { get; set; }
    public decimal? BudgetMax { get; set; }
    public string? InterestedAreas { get; set; }  // "London,Paris"
    public string? Notes { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public LeadSource? LeadSource { get; set; }
    public User? AssignedSales { get; set; }
    public ICollection<CustomerActivity> Activities { get; set; } = [];
    public ICollection<Transaction> Transactions { get; set; } = [];
}

public class LeadSource
{
    public int SourceId { get; set; }
    public string SourceName { get; set; } = string.Empty;
    public ICollection<Customer> Customers { get; set; } = [];
}

public class CustomerActivity
{
    public int ActivityId { get; set; }
    public int CustomerId { get; set; }
    public int SalesUserId { get; set; }
    public ActivityType ActivityType { get; set; }
    public string? Subject { get; set; }
    public string? Description { get; set; }
    public DateTime? ScheduledAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string? Outcome { get; set; }
    public string? NextAction { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Customer Customer { get; set; } = null!;
    public User SalesUser { get; set; } = null!;
}
