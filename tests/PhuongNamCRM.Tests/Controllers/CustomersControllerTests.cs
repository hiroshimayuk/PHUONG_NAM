using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using PhuongNamCRM.API.Controllers;
using PhuongNamCRM.Application.DTOs;
using PhuongNamCRM.Application.Interfaces;
using PhuongNamCRM.Domain.Entities;
using PhuongNamCRM.Domain.Enums;
using FluentAssertions;
using System.Security.Claims;

namespace PhuongNamCRM.Tests.Controllers;

/// <summary>
/// Unit tests cho CustomersController — dùng Mock repository
/// </summary>
public class CustomersControllerTests
{
    private readonly Mock<ICustomerRepository> _repoMock;
    private readonly CustomersController _sut;

    public CustomersControllerTests()
    {
        _repoMock = new Mock<ICustomerRepository>();
        _sut = new CustomersController(_repoMock.Object);

        // Thiết lập User Claims (QuanLy role)
        SetupUserContext(userId: 2, role: "QuanLy");
    }

    private void SetupUserContext(int userId, string role)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim(ClaimTypes.Role, role),
            new Claim(ClaimTypes.Email, "test@phuongnam.vn")
        };
        var identity = new ClaimsIdentity(claims, "TestAuth");
        var principal = new ClaimsPrincipal(identity);

        _sut.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = principal }
        };
    }

    // ── GetAll ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetAll_ShouldReturn200WithPagedResult()
    {
        // Arrange
        var customers = new[]
        {
            BuildCustomer(1, "Nguyễn Văn An"),
            BuildCustomer(2, "Trần Thị Bình")
        };

        _repoMock
            .Setup(r => r.GetPagedAsync(It.IsAny<CustomerFilter>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((customers, 2));

        // Act
        var result = await _sut.GetAll(new CustomerFilter(), CancellationToken.None);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.StatusCode.Should().Be(200);
    }

    [Fact]
    public async Task GetAll_EmptyResult_ShouldReturnEmptyList()
    {
        _repoMock
            .Setup(r => r.GetPagedAsync(It.IsAny<CustomerFilter>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Array.Empty<Customer>(), 0));

        var result = await _sut.GetAll(new CustomerFilter(), CancellationToken.None);

        result.Should().BeOfType<OkObjectResult>();
    }

    // ── GetById ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetById_ExistingCustomer_ShouldReturn200()
    {
        // Arrange
        var customer = BuildCustomer(1, "Khách Hàng 1", assignedSalesId: 2);
        _repoMock
            .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(customer);

        // Act
        var result = await _sut.GetById(1, CancellationToken.None);

        // Assert
        result.Should().BeOfType<OkObjectResult>()
            .Which.StatusCode.Should().Be(200);
    }

    [Fact]
    public async Task GetById_NotFound_ShouldReturn404()
    {
        _repoMock
            .Setup(r => r.GetByIdAsync(99, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Customer?)null);

        var result = await _sut.GetById(99, CancellationToken.None);

        result.Should().BeOfType<NotFoundObjectResult>()
            .Which.StatusCode.Should().Be(404);
    }

    // ── Create ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Create_ValidDto_ShouldReturn201()
    {
        // Arrange
        var dto = new CreateCustomerDto(
            FullName: "Nguyễn Văn Test",
            PhoneNumber: "0901234567",
            Email: "test@gmail.com",
            IdentityNumber: "079123456789",
            LeadSourceId: null,
            BudgetMin: null,
            BudgetMax: null,
            InterestedAreas: "London"
        );

        var created = BuildCustomer(5, dto.FullName);
        _repoMock
            .Setup(r => r.CreateAsync(It.IsAny<Customer>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(created);

        // Act
        var result = await _sut.Create(dto, CancellationToken.None);

        // Assert
        result.Should().BeOfType<CreatedAtActionResult>()
            .Which.StatusCode.Should().Be(201);
    }

    [Fact]
    public async Task Create_ShouldPassIdentityNumberToEntity()
    {
        // Arrange
        const string cccd = "079123456789";
        var dto = new CreateCustomerDto("Test", "0901234567", null, cccd, null, null, null, null);

        Customer? captured = null;
        _repoMock
            .Setup(r => r.CreateAsync(It.IsAny<Customer>(), It.IsAny<CancellationToken>()))
            .Callback<Customer, CancellationToken>((c, _) => captured = c)
            .ReturnsAsync(BuildCustomer(1, "Test"));

        // Act
        await _sut.Create(dto, CancellationToken.None);

        // Assert — IdentityNumber được pass vào entity (repo sẽ encrypt)
        captured.Should().NotBeNull();
        captured!.IdentityNumber.Should().Be(cccd);
    }

    // ── LogActivity ───────────────────────────────────────────────────────────

    [Fact]
    public async Task LogActivity_ValidActivityType_ShouldReturn200()
    {
        // Arrange
        var customer = BuildCustomer(1, "Test");
        _repoMock.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(customer);
        _repoMock.Setup(r => r.AddActivityAsync(It.IsAny<CustomerActivity>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var dto = new LogActivityDto("Call", "Tư vấn sản phẩm", "Khách quan tâm London", null, "Gửi brochure");

        // Act
        var result = await _sut.LogActivity(1, dto, CancellationToken.None);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task LogActivity_InvalidActivityType_ShouldReturn400()
    {
        var customer = BuildCustomer(1, "Test");
        _repoMock.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(customer);

        var dto = new LogActivityDto("INVALID_TYPE", null, null, null, null);

        var result = await _sut.LogActivity(1, dto, CancellationToken.None);

        result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task LogActivity_CustomerNotFound_ShouldReturn404()
    {
        _repoMock.Setup(r => r.GetByIdAsync(99, It.IsAny<CancellationToken>())).ReturnsAsync((Customer?)null);

        var dto = new LogActivityDto("Call", null, null, null, null);
        var result = await _sut.LogActivity(99, dto, CancellationToken.None);

        result.Should().BeOfType<NotFoundObjectResult>();
    }

    // ── Helpers ───────────────────────────────────────────────────────────────

    private static Customer BuildCustomer(int id, string name, int? assignedSalesId = null) =>
        new()
        {
            CustomerId = id,
            FullName = name,
            PhoneNumber = $"090{id:D7}",
            LeadStatus = LeadStatus.New,
            Priority = CustomerPriority.Warm,
            AssignedSalesId = assignedSalesId,
            AssignedSales = assignedSalesId.HasValue ? new User { UserId = assignedSalesId.Value, FullName = "Sales Test" } : null,
            IsActive = true,
            Activities = [],
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
}
