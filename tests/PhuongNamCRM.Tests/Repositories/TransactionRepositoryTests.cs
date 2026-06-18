using Microsoft.EntityFrameworkCore;
using PhuongNamCRM.Application.Interfaces;
using PhuongNamCRM.Domain.Entities;
using PhuongNamCRM.Domain.Enums;
using PhuongNamCRM.Infrastructure.Persistence;
using PhuongNamCRM.Infrastructure.Repositories;
using FluentAssertions;
using Moq;

namespace PhuongNamCRM.Tests.Repositories;

public class TransactionRepositoryTests : IDisposable
{
    private readonly AppDbContext _db;
    private readonly Mock<ICommissionRuleRepository> _mockCommissionRules;
    private readonly TransactionRepository _sut;

    public TransactionRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .ConfigureWarnings(w =>
            {
                w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.InMemoryEventId.TransactionIgnoredWarning);
                w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning);
            })
            .Options;

        _db = new AppDbContext(options);
        _mockCommissionRules = new Mock<ICommissionRuleRepository>();
        _sut = new TransactionRepository(_db, _mockCommissionRules.Object);
    }

    [Fact]
    public async Task CreateAsync_WithoutCoSales_ShouldCreateSingleCommission()
    {
        // Arrange
        _mockCommissionRules.Setup(r => r.GetRateAsync(It.IsAny<int>(), It.IsAny<decimal>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(0.02m);

        var transaction = new Transaction
        {
            PropertyId = 1,
            CustomerId = 1,
            SalesUserId = 1,
            AgreedPrice = 1_000_000_000,
            DiscountAmount = 0,
            Status = TransactionStatus.Draft
        };
        var schedules = new List<PaymentSchedule>();

        // Act
        var created = await _sut.CreateAsync(transaction, schedules);

        // Assert
        var inDb = await _db.Transactions
            .Include(t => t.Commissions)
            .FirstOrDefaultAsync(t => t.TransactionId == created.TransactionId);

        inDb.Should().NotBeNull();
        inDb!.Commissions.Should().HaveCount(1);
        
        var commission = inDb.Commissions.First();
        commission.SalesUserId.Should().Be(1);
        commission.CommissionRate.Should().Be(0.02m);
        commission.CommissionAmount.Should().Be(20_000_000);
    }

    [Fact]
    public async Task CreateAsync_WithCoSales_ShouldCreateMultipleCommissions()
    {
        // Arrange
        _mockCommissionRules.Setup(r => r.GetRateAsync(It.IsAny<int>(), It.IsAny<decimal>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(0.02m);

        var transaction = new Transaction
        {
            PropertyId = 1,
            CustomerId = 1,
            SalesUserId = 1,
            CoSalesUserId = 2,
            CoSalesSplitPercentage = 0.4m,
            AgreedPrice = 1_000_000_000,
            DiscountAmount = 0,
            Status = TransactionStatus.Draft
        };
        var schedules = new List<PaymentSchedule>();

        // Act
        var created = await _sut.CreateAsync(transaction, schedules);

        // Assert
        var inDb = await _db.Transactions
            .Include(t => t.Commissions)
            .FirstOrDefaultAsync(t => t.TransactionId == created.TransactionId);

        inDb.Should().NotBeNull();
        inDb!.Commissions.Should().HaveCount(2);

        var mainCommission = inDb.Commissions.FirstOrDefault(c => c.SalesUserId == 1);
        mainCommission.Should().NotBeNull();
        mainCommission!.CommissionRate.Should().Be(0.012m); // 0.02 * 0.6
        mainCommission.CommissionAmount.Should().Be(12_000_000);

        var coSalesCommission = inDb.Commissions.FirstOrDefault(c => c.SalesUserId == 2);
        coSalesCommission.Should().NotBeNull();
        coSalesCommission!.CommissionRate.Should().Be(0.008m); // 0.02 * 0.4
        coSalesCommission.CommissionAmount.Should().Be(8_000_000);
    }

    [Fact]
    public async Task UpdateStatusAsync_Approved_ShouldUpdateStatusAndDate()
    {
        // Arrange
        var transaction = new Transaction
        {
            PropertyId = 1,
            CustomerId = 1,
            SalesUserId = 1,
            AgreedPrice = 1_000_000_000,
            DiscountAmount = 0,
            Status = TransactionStatus.PendingApproval
        };
        _db.Transactions.Add(transaction);
        await _db.SaveChangesAsync();

        // Act
        await _sut.UpdateStatusAsync(transaction.TransactionId, TransactionStatus.Approved, 99);

        // Assert
        var inDb = await _db.Transactions.FindAsync(transaction.TransactionId);
        inDb!.Status.Should().Be(TransactionStatus.Approved);
        inDb.ApprovedByUserId.Should().Be(99);
        inDb.ApprovedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(2));
    }

    public void Dispose()
    {
        _db.Dispose();
    }
}
