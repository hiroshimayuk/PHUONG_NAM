namespace PhuongNamCRM.Domain.Entities;

/// <summary>
/// Chiến dịch marketing (Campaign)
/// </summary>
public class Campaign
{
    public int CampaignId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Channel { get; set; } = string.Empty; // Facebook Ads, Zalo OA, Email, Google Ads, Giới thiệu, Landing Page
    public decimal Budget { get; set; }
    public decimal Spent { get; set; }
    public CampaignStatus Status { get; set; } = CampaignStatus.Active;
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public int CreatedByUserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public User? CreatedByUser { get; set; }
    public ICollection<CampaignLead> CampaignLeads { get; set; } = [];
}

/// <summary>
/// Liên kết giữa Campaign và Customer (leads thu được từ chiến dịch)
/// </summary>
public class CampaignLead
{
    public int CampaignLeadId { get; set; }
    public int CampaignId { get; set; }
    public int CustomerId { get; set; }
    public DateTime AddedAt { get; set; } = DateTime.UtcNow;
    public string? Note { get; set; }

    // Navigation
    public Campaign Campaign { get; set; } = null!;
    public Customer Customer { get; set; } = null!;
}

public enum CampaignStatus
{
    Draft = 0,
    Active = 1,
    Paused = 2,
    Ended = 3
}
