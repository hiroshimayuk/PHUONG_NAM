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
}

public interface ICustomerRepository
{
    Task<(IEnumerable<Customer> Items, int Total)> GetPagedAsync(CustomerFilter filter, CancellationToken ct = default);
    Task<Customer?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Customer> CreateAsync(Customer customer, CancellationToken ct = default);
    Task UpdateAsync(Customer customer, CancellationToken ct = default);
    Task AddActivityAsync(CustomerActivity activity, CancellationToken ct = default);
}

public interface IProjectRepository
{
    Task<IEnumerable<Project>> GetAllWithSubdivisionsAsync(CancellationToken ct = default);
    Task<Project?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Project> CreateAsync(Project project, CancellationToken ct = default);
    Task<Subdivision> AddSubdivisionAsync(Subdivision subdivision, CancellationToken ct = default);
    Task<IEnumerable<Subdivision>> GetSubdivisionsAsync(int projectId, CancellationToken ct = default);
}

public interface ITransactionRepository
{
    Task<(IEnumerable<Transaction> Items, int Total)> GetPagedAsync(TransactionFilter filter, CancellationToken ct = default);
    Task<Transaction?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Transaction> CreateAsync(Transaction transaction, IEnumerable<PaymentSchedule> schedules, CancellationToken ct = default);
    Task UpdateStatusAsync(int transactionId, TransactionStatus status, int approvedByUserId, CancellationToken ct = default);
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
}

// Filter/Summary DTOs for repository layer
public record PropertyFilter(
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
    int? CustomerId = null,
    int? PropertyId = null,
    int? SalesUserId = null,
    string? Status = null,
    int Page = 1,
    int PageSize = 20
);
