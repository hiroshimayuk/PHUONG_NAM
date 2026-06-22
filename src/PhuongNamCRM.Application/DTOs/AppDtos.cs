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
    string? Notes,
    int? Floor = null,
    string? BuildingBlock = null,
    int? Bedrooms = null,
    int? Bathrooms = null,
    string? BalconyDirection = null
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
    int? Floor,
    string? BuildingBlock,
    int? Bedrooms,
    int? Bathrooms,
    string? BalconyDirection,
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

public record ImportResultDto(
    int TotalRows,
    int SuccessCount,
    int ErrorCount,
    IEnumerable<string> Errors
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
    string? IdentityNumber,    // CCCD/CMND — sẽ được mã hóa AES-256-GCM trước khi lưu DB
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
    IEnumerable<PaymentScheduleInputDto> PaymentSchedules,
    int? CoSalesUserId = null,
    decimal? CoSalesSplitPercentage = null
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
    string? ContractUrl,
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
    string? ContractUrl,
    DateTime? SignedAt,
    DateTime CreatedAt,
    DateTime? ApprovedAt,
    string? ApprovedByName,
    IEnumerable<PaymentScheduleDto> PaymentSchedules,
    IEnumerable<CommissionDto> Commissions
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

public record CommissionDto(int CommissionId, int TransactionId, string SalesName, string PropertyCode, string SubdivisionName, string CustomerName, decimal TransactionValue, decimal CommissionRate, decimal CommissionAmount, string Status, DateTime? PaidAt, DateTime CreatedAt);

// ─── Tasks ────────────────────────────────────────────────────────────────────
public record AppTaskDto(int TaskId, int AssignedUserId, string AssignedUserName, string Title, string? Description, DateTime? DueDate, bool IsCompleted, int? RelatedCustomerId, string? RelatedCustomerName, DateTime CreatedAt, DateTime UpdatedAt);
public record CreateTaskDto(string Title, string? Description, DateTime? DueDate, int? RelatedCustomerId);
public record UpdateTaskDto(string Title, string? Description, DateTime? DueDate, bool IsCompleted, int? RelatedCustomerId);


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

// --- Campaign DTOs ---
public record CampaignListItemDto(
    int CampaignId,
    string Name,
    string? Description,
    string Channel,
    decimal Budget,
    decimal Spent,
    int LeadCount,
    string Status,
    DateOnly StartDate,
    DateOnly? EndDate,
    string CreatedByName,
    DateTime CreatedAt
);

public record CampaignDetailDto(
    int CampaignId,
    string Name,
    string? Description,
    string Channel,
    decimal Budget,
    decimal Spent,
    string Status,
    DateOnly StartDate,
    DateOnly? EndDate,
    string CreatedByName,
    DateTime CreatedAt,
    IEnumerable<CampaignLeadDto> Leads
);

public record CampaignLeadDto(
    int CampaignLeadId,
    int CustomerId,
    string CustomerName,
    string CustomerPhone,
    string LeadStatus,
    DateTime AddedAt,
    string? Note
);

public record CreateCampaignDto(
    string Name,
    string? Description,
    string Channel,
    decimal Budget,
    DateOnly StartDate,
    DateOnly? EndDate
);

public record UpdateCampaignDto(
    string? Name,
    string? Description,
    string? Channel,
    decimal? Budget,
    decimal? Spent,
    string? Status,
    DateOnly? EndDate
);

public record AddCampaignLeadDto(
    int CustomerId,
    string? Note
);

public record CampaignStatsDto(
    int TotalCampaigns,
    int ActiveCampaigns,
    decimal TotalBudget,
    decimal TotalSpent,
    int TotalLeads,
    IEnumerable<ChannelStatsDto> ByChannel
);

public record ChannelStatsDto(
    string Channel,
    int LeadCount,
    int CampaignCount,
    decimal TotalSpent
);

// --- Account / Profile DTOs ---
public record UserProfileDto(
    int UserId,
    string FullName,
    string Email,
    string? PhoneNumber,
    string? AvatarUrl,
    string Role,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

public record UpdateProfileDto(
    string FullName,
    string? PhoneNumber,
    string? AvatarUrl
);

public record ChangePasswordDto(
    string CurrentPassword,
    string NewPassword,
    string ConfirmPassword
);

// --- User Management (Admin) DTOs ---
public record UserListItemDto(
    int UserId,
    string FullName,
    string Email,
    string? PhoneNumber,
    string? AvatarUrl,
    string Role,
    int RoleId,
    bool IsActive,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

public record CreateUserDto(
    string FullName,
    string Email,
    string Password,
    int RoleId,
    string? PhoneNumber
);

public record AdminUpdateUserDto(
    string FullName,
    string Email,
    int RoleId,
    string? PhoneNumber
);

public record AdminResetPasswordDto(
    string NewPassword
);

// --- Commission Rules DTOs ---
public record CommissionRuleDto(
    int RuleId,
    int? PropertyTypeId,
    string? PropertyTypeName,
    string RuleName,
    decimal Rate,
    string RateDisplay,      // "2.00%"
    string? Description,
    bool IsActive,
    DateTime UpdatedAt
);

public record CreateCommissionRuleDto(
    int? PropertyTypeId,
    string RuleName,
    decimal Rate,
    string? Description
);

public record UpdateCommissionRuleDto(
    string RuleName,
    decimal Rate,
    string? Description
);
