namespace PhuongNamCRM.Application.DTOs;

// --- Property DTOs ---
public record PropertyListItemDto(
    int PropertyId,
    string TechnicalCode,
    string? CommercialCode,
    string Subdivision,
    string Project,
    string PropertyType,
    decimal? LandArea,
    decimal? FloorArea,
    decimal? Frontage,
    string? Direction,
    decimal? OfficialPrice,
    decimal? PricePerM2,
    decimal? PriceRumorMin,
    decimal? PriceRumorMax,
    string SaleStatus,
    string ConstructionStatus,
    string? LegalStatus,
    string? Notes
);

public record PropertyDetailDto(
    int PropertyId,
    string TechnicalCode,
    string? CommercialCode,
    ProjectRefDto Project,
    SubdivisionRefDto Subdivision,
    string PropertyType,
    string ConstructionStatus,
    decimal? LandArea,
    decimal? FloorArea,
    decimal? Frontage,
    string? Direction,
    decimal? OfficialPrice,
    decimal? PriceRumorMin,
    decimal? PriceRumorMax,
    string SaleStatus,
    string? LegalStatus,
    string? Notes,
    IEnumerable<StatusHistoryDto> StatusHistory
);

public record ProjectRefDto(int ProjectId, string ProjectName);
public record SubdivisionRefDto(int SubdivisionId, string SubdivisionName);

public record StatusHistoryDto(
    string? OldStatus,
    string NewStatus,
    string ChangedBy,
    DateTime ChangedAt,
    string? Reason
);

public record UpdatePropertyStatusDto(string NewStatus, string? Reason);

public record PropertyStatsDto(
    int SubdivisionId,
    string SubdivisionName,
    int Total,
    int Available,
    int Reserved,
    int Deposited,
    int Sold,
    decimal TotalRevenue
);

public record PagedResultDto<T>(
    IEnumerable<T> Items,
    int TotalCount,
    int Page,
    int PageSize,
    int TotalPages
);

// --- Customer DTOs ---
public record CustomerListItemDto(
    int CustomerId,
    string FullName,
    string PhoneNumber,
    string? Email,
    string LeadStatus,
    string Priority,
    string? AssignedSalesName,
    string? InterestedAreas,
    DateTime CreatedAt
);

public record CreateCustomerDto(
    string FullName,
    string PhoneNumber,
    string? Email,
    int? LeadSourceId,
    decimal? BudgetMin,
    decimal? BudgetMax,
    string? InterestedAreas,
    int Priority = 2,
    string? Notes = null
);

public record LogActivityDto(
    string ActivityType,
    string? Subject,
    string? Description,
    DateTime? ScheduledAt,
    string? NextAction
);

// --- Transaction DTOs ---
public record CreateTransactionDto(
    int PropertyId,
    int CustomerId,
    decimal AgreedPrice,
    int? DiscountPolicyId,
    IEnumerable<PaymentScheduleInputDto> PaymentSchedules
);

public record PaymentScheduleInputDto(
    int InstallmentNo,
    string Description,
    decimal? Percentage,
    decimal Amount,
    DateOnly DueDate,
    string PaymentMethod = "TRANSFER"
);

public record ApproveTransactionDto(string Decision, string? Note);

// --- Auth DTOs ---
public record LoginDto(string Email, string Password);
public record RefreshTokenDto(string RefreshToken);
