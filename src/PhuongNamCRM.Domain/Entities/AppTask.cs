using System;

namespace PhuongNamCRM.Domain.Entities;

public class AppTask
{
    public int TaskId { get; set; }
    public int AssignedUserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime? DueDate { get; set; }
    public bool IsCompleted { get; set; }
    public int? RelatedCustomerId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public User AssignedUser { get; set; } = null!;
    public Customer? RelatedCustomer { get; set; }
}
