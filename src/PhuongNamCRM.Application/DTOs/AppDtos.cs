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

// --- Transaction DTOs ---
public record TransactionListItemDto(
    int TransactionId,
    string PropertyCode,
    string PropertyCommercialCode,
    string SubdivisionName,
    string CustomerName,
    string CustomerPhone,
    string SalesName,
    decimal AgreedPrice,
    decimal DiscountAmount,
    decimal FinalPrice,
    string Status,
    string? ContractNumber,
    DateTime CreatedAt,
    DateTime? ApprovedAt
);

public record TransactionDetailDto(
    int TransactionId,
    PropertyListItemDto Property,
    CustomerListItemDto Customer,
    string SalesName,
    decimal AgreedPrice,
    decimal DiscountAmount,
    decimal FinalPrice,
    string Status,
    string? ContractNumber,
    DateTime? SignedAt,
    DateTime CreatedAt,
    DateTime? ApprovedAt,
    string? ApprovedByName,
    IEnumerable<PaymentScheduleDto> PaymentSchedules,
    CommissionDto? Commission
);

public record PaymentScheduleDto(
    int ScheduleId,
    int InstallmentNo,
    string? Description,
    decimal? Percentage,
    decimal Amount,
    DateOnly DueDate,
    string PaymentMethod,
    decimal PaidAmount,
    string Status
);

public record CommissionDto(
    int CommissionId,
    int TransactionId,
    string SalesName,
    string PropertyCode,
    string SubdivisionName,
    string CustomerName,
    decimal AgreedPrice,
    decimal CommissionRate,
    decimal CommissionAmount,
    string Status,
    DateTime? PaidAt,
    DateTime CreatedAt
);

// --- Project DTOs ---
public record ProjectListItemDto(
    int ProjectId,
    string ProjectCode,
    string ProjectName,
    string? Location,
    bool IsActive,
    int SubdivisionCount,
    int TotalUnits,
    DateTime CreatedAt
);

public record SubdivisionDto(
    int SubdivisionId,
    int ProjectId,
    string SubdivisionCode,
    string SubdivisionName,
    int? TotalUnits,
    string? Description,
    int PropertyCount
);

public record CreateProjectDto(
    string ProjectCode,
    string ProjectName,
    string? Location,
    decimal? TotalArea,
    string? LegalStatus,
    DateOnly? StartDate
);

public record CreateSubdivisionDto(
    int ProjectId,
    string SubdivisionCode,
    string SubdivisionName,
    int? TotalUnits,
    string? Description
);
