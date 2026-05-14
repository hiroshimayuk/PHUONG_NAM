namespace PhuongNamCRM.Domain.Entities;

public class Project
{
    public int ProjectId { get; set; }
    public string ProjectCode { get; set; } = string.Empty;
    public string ProjectName { get; set; } = string.Empty;
    public string? Location { get; set; }
    public decimal? TotalArea { get; set; }
    public string? LegalStatus { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? ExpectedEndDate { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Subdivision> Subdivisions { get; set; } = [];
}

public class Subdivision
{
    public int SubdivisionId { get; set; }
    public int ProjectId { get; set; }
    public string SubdivisionCode { get; set; } = string.Empty;  // LDN, PAR, GNV
    public string SubdivisionName { get; set; } = string.Empty;  // London, Paris, Geneva
    public int? TotalUnits { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Project Project { get; set; } = null!;
    public ICollection<Property> Properties { get; set; } = [];
}
