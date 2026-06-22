using PhuongNamCRM.Domain.Entities;
using PhuongNamCRM.Domain.Enums;

namespace PhuongNamCRM.Application.Interfaces;

public interface IPropertyRepository
{
    Task<(IEnumerable<Property> Items, int Total)> GetPagedAsync(PropertyFilter filter, CancellationToken ct = default);
    Task<Property?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Property?> GetByIdWithHistoryAsync(int id, CancellationToken ct = default);
    Task UpdateStatusAsync(int propertyId, SaleStatus newStatus, int changedByUserId, string? reason, CancellationToken ct = default);
    Task<IEnumerable<PropertyStatsSummary>> GetStatisticsBySubdivisionAsync(int? projectId, CancellationToken ct = default);
    Task UpdateAsync(Property property, CancellationToken ct = default);
    Task AddRangeAsync(IEnumerable<Property> properties, CancellationToken ct = default);
    Task<IEnumerable<PropertyType>> GetPropertyTypesAsync(CancellationToken ct = default);
    Task<IEnumerable<ConstructionStatus>> GetConstructionStatusesAsync(CancellationToken ct = default);
    Task<HashSet<string>> GetExistingTechnicalCodesAsync(CancellationToken ct = default);
}

public interface ICustomerRepository
{
    Task<(IEnumerable<Customer> Items, int Total)> GetPagedAsync(CustomerFilter filter, CancellationToken ct = default);
    Task<Customer?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Customer> CreateAsync(Customer customer, CancellationToken ct = default);
    Task UpdateAsync(Customer customer, CancellationToken ct = default);
    Task AddActivityAsync(CustomerActivity activity, CancellationToken ct = default);
}

public interface ITaskRepository
{
    Task<(IEnumerable<AppTask> Items, int Total)> GetPagedAsync(TaskFilter filter, CancellationToken ct = default);
    Task<AppTask?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<AppTask> CreateAsync(AppTask task, CancellationToken ct = default);
    Task UpdateAsync(AppTask task, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}

public interface IProjectRepository
{
    Task<IEnumerable<Project>> GetAllWithSubdivisionsAsync(CancellationToken ct = default);
    Task<Project?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Project> CreateAsync(Project project, CancellationToken ct = default);
    Task UpdateAsync(Project project, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
    
    Task<Subdivision> AddSubdivisionAsync(Subdivision subdivision, CancellationToken ct = default);
    Task UpdateSubdivisionAsync(Subdivision subdivision, CancellationToken ct = default);
    Task DeleteSubdivisionAsync(int id, CancellationToken ct = default);
    
    Task<IEnumerable<Subdivision>> GetSubdivisionsAsync(int projectId, CancellationToken ct = default);
    Task<IEnumerable<Subdivision>> GetAllSubdivisionsAsync(CancellationToken ct = default);
}

public interface ITransactionRepository
{
    Task<(IEnumerable<Transaction> Items, int Total)> GetPagedAsync(TransactionFilter filter, CancellationToken ct = default);
    Task<Transaction?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Transaction> CreateAsync(Transaction transaction, IEnumerable<PaymentSchedule> schedules, CancellationToken ct = default);
    Task UpdateStatusAsync(int transactionId, TransactionStatus status, int approvedByUserId, CancellationToken ct = default);
    Task UpdateContractUrlAsync(int transactionId, string contractUrl, CancellationToken ct = default);
    Task<IEnumerable<Transaction>> GetByCustomerIdAsync(int customerId, CancellationToken ct = default);
    Task<IEnumerable<Commission>> GetCommissionsPagedAsync(int page, int pageSize, CancellationToken ct = default);
    Task<int> GetTotalCommissionsCountAsync(CancellationToken ct = default);
}

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<User?> GetByIdAsync(int id, CancellationToken ct = default);
    Task UpdateRefreshTokenAsync(int userId, string? token, DateTime? expiry, CancellationToken ct = default);
    Task<IEnumerable<User>> GetSalesUsersAsync(CancellationToken ct = default);
    Task<bool> UpdateProfileAsync(int userId, string fullName, string? phoneNumber, string? avatarUrl, CancellationToken ct = default);
    Task<bool> ChangePasswordAsync(int userId, string newPasswordHash, CancellationToken ct = default);
    // --- Admin user management ---
    Task<IEnumerable<User>> GetAllAsync(CancellationToken ct = default);
    Task<int> CreateAsync(User user, CancellationToken ct = default);
    Task<bool> AdminUpdateAsync(int userId, string fullName, string email, int roleId, string? phoneNumber, CancellationToken ct = default);
    Task<bool> ToggleActiveAsync(int userId, bool isActive, CancellationToken ct = default);
    Task<bool> AdminResetPasswordAsync(int userId, string newPasswordHash, CancellationToken ct = default);
    Task<bool> EmailExistsAsync(string email, int? excludeUserId = null, CancellationToken ct = default);
}

// Filter/Summary DTOs for repository layer
public record PropertyFilter(
    string? Search = null,
    int? ProjectId = null,
    int? SubdivisionId = null,
    string? SaleStatus = null,
    int? PropertyTypeId = null,
    decimal? MinPrice = null,
    decimal? MaxPrice = null,
    int Page = 1,
    int PageSize = 20,
    string SortBy = "propertyId",
    string SortDir = "asc"
);

public record CustomerFilter(
    string? LeadStatus = null,
    int? AssignedSalesId = null,
    string? Search = null,
    int Page = 1,
    int PageSize = 20
);

public record TaskFilter(
    int? AssignedUserId = null,
    bool? IsCompleted = null,
    string? Search = null,
    int Page = 1,
    int PageSize = 20
);

public record PropertyStatsSummary(
    int SubdivisionId,
    string SubdivisionName,
    int Total,
    int Available,
    int Reserved,
    int Deposited,
    int Sold,
    decimal TotalRevenue
);

public record TransactionFilter(
    string? Search = null,
    int? CustomerId = null,
    int? PropertyId = null,
    int? SalesUserId = null,
    string? Status = null,
    int Page = 1,
    int PageSize = 20
);

public interface ICampaignRepository
{
    Task<(IEnumerable<PhuongNamCRM.Domain.Entities.Campaign> Items, int Total)> GetPagedAsync(CampaignFilter filter, CancellationToken ct = default);
    Task<PhuongNamCRM.Domain.Entities.Campaign?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<PhuongNamCRM.Domain.Entities.Campaign?> GetByIdWithLeadsAsync(int id, CancellationToken ct = default);
    Task<PhuongNamCRM.Domain.Entities.Campaign> CreateAsync(PhuongNamCRM.Domain.Entities.Campaign campaign, CancellationToken ct = default);
    Task UpdateAsync(PhuongNamCRM.Domain.Entities.Campaign campaign, CancellationToken ct = default);
    Task<bool> AddLeadAsync(int campaignId, int customerId, string? note, CancellationToken ct = default);
    Task<bool> RemoveLeadAsync(int campaignId, int customerId, CancellationToken ct = default);
    Task<CampaignStatsSummary> GetStatsAsync(CancellationToken ct = default);
}

public record CampaignFilter(
    string? Status = null,
    string? Channel = null,
    string? Search = null,
    int Page = 1,
    int PageSize = 20
);

public record CampaignStatsSummary(
    int TotalCampaigns,
    int ActiveCampaigns,
    decimal TotalBudget,
    decimal TotalSpent,
    int TotalLeads
);

public interface ICommissionRuleRepository
{
    Task<IEnumerable<CommissionRule>> GetAllAsync(CancellationToken ct = default);
    Task<CommissionRule?> GetByIdAsync(int id, CancellationToken ct = default);
    /// <summary>Lấy rate theo PropertyTypeId. Fallback sang default (PropertyTypeId=null) nếu không tìm thấy.</summary>
    Task<decimal> GetRateAsync(int propertyTypeId, decimal transactionValue, CancellationToken ct = default);
    Task<CommissionRule> CreateAsync(CommissionRule rule, CancellationToken ct = default);
    Task<bool> UpdateAsync(CommissionRule rule, CancellationToken ct = default);
    Task<bool> ToggleActiveAsync(int ruleId, bool isActive, CancellationToken ct = default);
}
