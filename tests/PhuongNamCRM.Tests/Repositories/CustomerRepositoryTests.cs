using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using PhuongNamCRM.Application.Interfaces;
using PhuongNamCRM.Domain.Entities;
using PhuongNamCRM.Domain.Enums;
using PhuongNamCRM.Infrastructure.Persistence;
using PhuongNamCRM.Infrastructure.Repositories;
using PhuongNamCRM.Infrastructure.Security;
using FluentAssertions;

namespace PhuongNamCRM.Tests.Repositories;

/// <summary>
/// Unit tests cho CustomerRepository — tập trung vào encryption logic
/// </summary>
public class CustomerRepositoryTests : IDisposable
{
    private readonly AppDbContext _db;
    private readonly IEncryptionService _enc;
    private readonly CustomerRepository _sut;

    public CustomerRepositoryTests()
    {
        // InMemory DB với unique name để tránh conflict giữa các test
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .ConfigureWarnings(w =>
            {
                w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.InMemoryEventId.TransactionIgnoredWarning);
                // Ignore PendingModelChanges warning (seed data trong migration)
                w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning);
            })
            .Options;

        _db = new AppDbContext(options);
        // Không gọi EnsureCreated() để tránh conflict với HasData seed

        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Encryption:Key"] = "VJkhTLF0WiOii7HQvJUxKM2uZ05f5evsQXU6gQII9N4="
            })
            .Build();

        _enc = new AesGcmEncryptionService(config);
        _sut = new CustomerRepository(_db, _enc);
    }

    // ── CreateAsync — Encrypt CCCD ────────────────────────────────────────────

    [Fact]
    public async Task CreateAsync_WithIdentityNumber_ShouldEncryptBeforeSaving()
    {
        // Arrange
        const string cccd = "079123456789";
        var customer = BuildCustomer(cccd);

        // Act
        var created = await _sut.CreateAsync(customer);

        // Assert — trong DB phải là chuỗi encrypted
        var inDb = await _db.Customers.FindAsync(created.CustomerId);
        inDb!.IdentityNumber.Should().StartWith("ENC:v1:");
        inDb.IdentityNumber.Should().NotBe(cccd);
    }

    [Fact]
    public async Task CreateAsync_WithNullIdentityNumber_ShouldNotThrow()
    {
        // Arrange
        var customer = BuildCustomer(identityNumber: null);

        // Act
        var act = () => _sut.CreateAsync(customer);

        // Assert
        await act.Should().NotThrowAsync();
    }

    [Fact]
    public async Task CreateAsync_AlreadyEncryptedIdentityNumber_ShouldNotDoubleEncrypt()
    {
        // Arrange
        var enc = _enc.Encrypt("079123456789");
        var customer = BuildCustomer(enc);

        // Act
        await _sut.CreateAsync(customer);

        // Assert — chỉ 1 lớp mã hóa
        var inDb = await _db.Customers.FindAsync(customer.CustomerId);
        _enc.Decrypt(inDb!.IdentityNumber).Should().Be("079123456789");
    }

    // ── GetByIdAsync — Decrypt CCCD ───────────────────────────────────────────

    [Fact]
    public async Task GetByIdAsync_WithEncryptedCccd_ShouldReturnDecrypted()
    {
        // Arrange
        const string cccd = "001099001234";
        var customer = BuildCustomer(cccd);
        await _sut.CreateAsync(customer);

        // Act
        var result = await _sut.GetByIdAsync(customer.CustomerId);

        // Assert — CCCD được giải mã trong detail view
        result.Should().NotBeNull();
        result!.IdentityNumber.Should().Be(cccd);
    }

    [Fact]
    public async Task GetByIdAsync_NotFound_ShouldReturnNull()
    {
        var result = await _sut.GetByIdAsync(99999);
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetByIdAsync_WithNullCccd_ShouldReturnNull()
    {
        var customer = BuildCustomer(null);
        await _sut.CreateAsync(customer);

        var result = await _sut.GetByIdAsync(customer.CustomerId);
        result!.IdentityNumber.Should().BeNull();
    }

    // ── GetPagedAsync — CCCD masked ───────────────────────────────────────────

    [Fact]
    public async Task GetPagedAsync_EncryptedCccd_ShouldBeMasked()
    {
        // Arrange
        await _sut.CreateAsync(BuildCustomer("079000000001"));
        await _sut.CreateAsync(BuildCustomer("079000000002"));

        var filter = new CustomerFilter(Page: 1, PageSize: 20);

        // Act
        var (items, _) = await _sut.GetPagedAsync(filter);

        // Assert — danh sách chỉ hiện ***ENCRYPTED*** thay vì CCCD thật
        items.Should().AllSatisfy(c =>
        {
            if (c.IdentityNumber is not null)
                c.IdentityNumber.Should().Be("***ENCRYPTED***");
        });
    }

    [Fact]
    public async Task GetPagedAsync_ShouldFilterByLeadStatus()
    {
        // Arrange
        await _sut.CreateAsync(BuildCustomer(null, LeadStatus.New));
        await _sut.CreateAsync(BuildCustomer(null, LeadStatus.Negotiating));

        // Act
        var filter = new CustomerFilter(LeadStatus: "New", Page: 1, PageSize: 20);
        var (items, total) = await _sut.GetPagedAsync(filter);

        // Assert
        total.Should().Be(1);
        items.Should().AllSatisfy(c => c.LeadStatus.Should().Be(LeadStatus.New));
    }

    [Fact]
    public async Task GetPagedAsync_ShouldFilterBySearch()
    {
        // Arrange
        await _sut.CreateAsync(BuildCustomer(null, name: "Nguyễn Văn An"));
        await _sut.CreateAsync(BuildCustomer(null, name: "Trần Thị Bình"));

        // Act
        var filter = new CustomerFilter(Search: "Nguyễn", Page: 1, PageSize: 20);
        var (items, total) = await _sut.GetPagedAsync(filter);

        // Assert
        total.Should().Be(1);
        items.First().FullName.Should().Contain("Nguyễn");
    }

    // ── UpdateAsync — re-encrypt if changed ───────────────────────────────────

    [Fact]
    public async Task UpdateAsync_ChangedIdentityNumber_ShouldEncryptNew()
    {
        // Arrange
        var customer = BuildCustomer("079000000001");
        await _sut.CreateAsync(customer);

        // Act — cập nhật CCCD mới (plaintext)
        customer.IdentityNumber = "001000000002";
        await _sut.UpdateAsync(customer);

        // Assert
        var inDb = await _db.Customers.FindAsync(customer.CustomerId);
        inDb!.IdentityNumber.Should().StartWith("ENC:v1:");
        _enc.Decrypt(inDb.IdentityNumber).Should().Be("001000000002");
    }

    // ── Helpers ───────────────────────────────────────────────────────────────

    private static int _seq;
    private static Customer BuildCustomer(
        string? identityNumber = null,
        LeadStatus status = LeadStatus.New,
        string? name = null)
    {
        var seq = Interlocked.Increment(ref _seq);
        return new Customer
        {
            FullName = name ?? $"Khách Hàng Test {seq}",
            PhoneNumber = $"090{seq:D7}",
            IdentityNumber = identityNumber,
            LeadStatus = status,
            Priority = CustomerPriority.Warm,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }

    public void Dispose()
    {
        _db.Dispose();
    }
}
