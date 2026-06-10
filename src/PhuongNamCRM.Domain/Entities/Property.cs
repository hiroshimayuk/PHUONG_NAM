using PhuongNamCRM.Domain.Enums;

namespace PhuongNamCRM.Domain.Entities;

public class Property
{
    public int PropertyId { get; set; }
    public int SubdivisionId { get; set; }
    public int PropertyTypeId { get; set; }
    public int ConstructionStatusId { get; set; }

    public string TechnicalCode { get; set; } = string.Empty;  // GV3.1.2
    public string? CommercialCode { get; set; }                // L12
    public string? RoadName { get; set; }

    public decimal? LandArea { get; set; }
    public decimal? FloorArea { get; set; }
    public decimal? Frontage { get; set; }

    public decimal? PriceRumorMin { get; set; }
    public decimal? PriceRumorMax { get; set; }
    public decimal? OfficialPrice { get; set; }

    public SaleStatus SaleStatus { get; set; } = SaleStatus.Available;
    public string? Direction { get; set; }
    public string? LegalStatus { get; set; }
    
    // Chung cư / Căn hộ
    public int? Floor { get; set; }
    public string? BuildingBlock { get; set; }
    public int? Bedrooms { get; set; }
    public int? Bathrooms { get; set; }
    public string? BalconyDirection { get; set; }

    public string? Notes { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public Subdivision Subdivision { get; set; } = null!;
    public PropertyType PropertyType { get; set; } = null!;
    public ConstructionStatus ConstructionStatus { get; set; } = null!;
    public ICollection<PropertyStatusHistory> StatusHistory { get; set; } = [];
    public ICollection<Transaction> Transactions { get; set; } = [];
}

public class PropertyType
{
    public int PropertyTypeId { get; set; }
    public string TypeCode { get; set; } = string.Empty;  // BT, NP, CH, LO
    public string TypeName { get; set; } = string.Empty;
    public ICollection<Property> Properties { get; set; } = [];
}

public class ConstructionStatus
{
    public int StatusId { get; set; }
    public string StatusCode { get; set; } = string.Empty;
    public string StatusName { get; set; } = string.Empty;
    public ICollection<Property> Properties { get; set; } = [];
}

public class PropertyStatusHistory
{
    public int HistoryId { get; set; }
    public int PropertyId { get; set; }
    public int ChangedByUserId { get; set; }
    public string? OldStatus { get; set; }
    public string NewStatus { get; set; } = string.Empty;
    public string? Reason { get; set; }
    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;

    public Property Property { get; set; } = null!;
    public User ChangedByUser { get; set; } = null!;
}
