using Microsoft.EntityFrameworkCore;
using PhuongNamCRM.Domain.Entities;
using PhuongNamCRM.Infrastructure.Persistence;
using PhuongNamCRM.Infrastructure.Repositories;
using FluentAssertions;

namespace PhuongNamCRM.Tests.Repositories;

public class CommissionRuleRepositoryTests : IDisposable
{
    private readonly AppDbContext _db;
    private readonly CommissionRuleRepository _sut;

    public CommissionRuleRepositoryTests()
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
        _sut = new CommissionRuleRepository(_db);
    }

    [Fact]
    public async Task GetRateAsync_ShouldReturnHighestMatchingMinTransactionValue()
    {
        // Arrange
        var propertyTypeId = 1;
        await _db.CommissionRules.AddRangeAsync(
            new CommissionRule { RuleName = "Tier 1", PropertyTypeId = propertyTypeId, Rate = 0.01m, MinTransactionValue = 0, IsActive = true },
            new CommissionRule { RuleName = "Tier 2", PropertyTypeId = propertyTypeId, Rate = 0.015m, MinTransactionValue = 2_000_000_000, IsActive = true },
            new CommissionRule { RuleName = "Tier 3", PropertyTypeId = propertyTypeId, Rate = 0.02m, MinTransactionValue = 5_000_000_000, IsActive = true }
        );
        await _db.SaveChangesAsync();

        // Act & Assert
        var rate1 = await _sut.GetRateAsync(propertyTypeId, 1_000_000_000);
        rate1.Should().Be(0.01m);

        var rate2 = await _sut.GetRateAsync(propertyTypeId, 3_000_000_000);
        rate2.Should().Be(0.015m);

        var rate3 = await _sut.GetRateAsync(propertyTypeId, 6_000_000_000);
        rate3.Should().Be(0.02m);
    }

    [Fact]
    public async Task GetRateAsync_ShouldFallbackToDefaultIfSpecificNotFound()
    {
        // Arrange
        await _db.CommissionRules.AddRangeAsync(
            new CommissionRule { RuleName = "Default Tier 1", PropertyTypeId = null, Rate = 0.02m, MinTransactionValue = 0, IsActive = true },
            new CommissionRule { RuleName = "Default Tier 2", PropertyTypeId = null, Rate = 0.03m, MinTransactionValue = 10_000_000_000, IsActive = true }
        );
        await _db.SaveChangesAsync();

        // Act & Assert
        var rate1 = await _sut.GetRateAsync(999, 1_000_000_000);
        rate1.Should().Be(0.02m);

        var rate2 = await _sut.GetRateAsync(999, 15_000_000_000);
        rate2.Should().Be(0.03m);
    }

    public void Dispose()
    {
        _db.Dispose();
    }
}
