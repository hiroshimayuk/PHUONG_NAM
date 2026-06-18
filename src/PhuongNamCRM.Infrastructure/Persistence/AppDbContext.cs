using Microsoft.EntityFrameworkCore;
using PhuongNamCRM.Domain.Entities;

namespace PhuongNamCRM.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<Subdivision> Subdivisions => Set<Subdivision>();
    public DbSet<PropertyType> PropertyTypes => Set<PropertyType>();
    public DbSet<ConstructionStatus> ConstructionStatuses => Set<ConstructionStatus>();
    public DbSet<Property> Properties => Set<Property>();
    public DbSet<PropertyStatusHistory> PropertyStatusHistories => Set<PropertyStatusHistory>();
    public DbSet<LeadSource> LeadSources => Set<LeadSource>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<CustomerActivity> CustomerActivities => Set<CustomerActivity>();
    public DbSet<DiscountPolicy> DiscountPolicies => Set<DiscountPolicy>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<PaymentSchedule> PaymentSchedules => Set<PaymentSchedule>();
    public DbSet<Commission> Commissions => Set<Commission>();
    public DbSet<Campaign> Campaigns => Set<Campaign>();
    public DbSet<CampaignLead> CampaignLeads => Set<CampaignLead>();
    public DbSet<CommissionRule> CommissionRules => Set<CommissionRule>();
    public DbSet<AppTask> AppTasks => Set<AppTask>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        // Seed data
        modelBuilder.Entity<Role>().HasData(
            new Role { RoleId = 1, RoleName = "GiamDoc", Description = "Ban Giám đốc" },
            new Role { RoleId = 2, RoleName = "QuanLy", Description = "Quản lý" },
            new Role { RoleId = 3, RoleName = "Sales", Description = "Nhân viên kinh doanh" },
            new Role { RoleId = 4, RoleName = "Marketing", Description = "Nhân viên Marketing" }
        );

        modelBuilder.Entity<PropertyType>().HasData(
            new PropertyType { PropertyTypeId = 1, TypeCode = "BT", TypeName = "Biệt Thự" },
            new PropertyType { PropertyTypeId = 2, TypeCode = "NP", TypeName = "Nhà Phố" },
            new PropertyType { PropertyTypeId = 3, TypeCode = "CH", TypeName = "Căn Hộ" },
            new PropertyType { PropertyTypeId = 4, TypeCode = "LO", TypeName = "Lô Đất" }
        );

        modelBuilder.Entity<ConstructionStatus>().HasData(
            new ConstructionStatus { StatusId = 1, StatusCode = "CHUA_THI_CONG", StatusName = "Chưa thi công" },
            new ConstructionStatus { StatusId = 2, StatusCode = "DANG_THI_CONG", StatusName = "Đang thi công" },
            new ConstructionStatus { StatusId = 3, StatusCode = "DA_CAT_NOC", StatusName = "Đã cất nóc" },
            new ConstructionStatus { StatusId = 4, StatusCode = "HOAN_THIEN", StatusName = "Hoàn thiện" },
            new ConstructionStatus { StatusId = 5, StatusCode = "DA_NGHIEM_THU", StatusName = "Đã nghiệm thu" }
        );

        modelBuilder.Entity<LeadSource>().HasData(
            new LeadSource { SourceId = 1, SourceName = "Facebook" },
            new LeadSource { SourceId = 2, SourceName = "Zalo" },
            new LeadSource { SourceId = 3, SourceName = "Landing Page" },
            new LeadSource { SourceId = 4, SourceName = "Giới thiệu" },
            new LeadSource { SourceId = 5, SourceName = "Sự kiện" }
        );

        // Seed admin & demo users
        // Password: Admin@2025  →  BCrypt hash
        // Seed users — Password cho cả 3 tài khoản: Admin@2025
        // BCrypt hash (cost=11, đã verify): $2a$11$dP9uRj09EsoNn2v.vhtl7.l1P0lXjBFKwyr34Za1D1eDBrNSbyPCi
        const string defaultPasswordHash = "$2a$11$dP9uRj09EsoNn2v.vhtl7.l1P0lXjBFKwyr34Za1D1eDBrNSbyPCi";
        modelBuilder.Entity<User>().HasData(
            new User
            {
                UserId = 1,
                FullName = "Nguyễn Văn Giám Đốc",
                Email = "giamdoc@phuongnam.vn",
                PasswordHash = defaultPasswordHash,
                PhoneNumber = "0901000001",
                RoleId = 1, // GiamDoc
                IsActive = true,
                CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new User
            {
                UserId = 2,
                FullName = "Trần Thị Quản Lý",
                Email = "quanly@phuongnam.vn",
                PasswordHash = defaultPasswordHash,
                PhoneNumber = "0901000002",
                RoleId = 2, // QuanLy
                IsActive = true,
                CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new User
            {
                UserId = 3,
                FullName = "Lê Văn Sales",
                Email = "sales@phuongnam.vn",
                PasswordHash = defaultPasswordHash,
                PhoneNumber = "0901000003",
                RoleId = 3, // Sales
                IsActive = true,
                CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            }
        );

        // Seed commission rules — 1 default + theo từng loại BĐS
        var seedDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        modelBuilder.Entity<CommissionRule>().HasData(
            new CommissionRule { RuleId = 1, PropertyTypeId = null, RuleName = "Mặc định (Default)",        Rate = 0.02m, Description = "Áp dụng cho tất cả loại BĐS chưa có quy tắc riêng", IsActive = true, CreatedAt = seedDate, UpdatedAt = seedDate },
            new CommissionRule { RuleId = 2, PropertyTypeId = 1,    RuleName = "Biệt Thự",                  Rate = 0.025m, Description = "Hoa hồng 2.5% cho Biệt Thự",  IsActive = true, CreatedAt = seedDate, UpdatedAt = seedDate },
            new CommissionRule { RuleId = 3, PropertyTypeId = 2,    RuleName = "Nhà Phố",                   Rate = 0.02m,  Description = "Hoa hồng 2% cho Nhà Phố",    IsActive = true, CreatedAt = seedDate, UpdatedAt = seedDate },
            new CommissionRule { RuleId = 4, PropertyTypeId = 3,    RuleName = "Căn Hộ",                    Rate = 0.015m, Description = "Hoa hồng 1.5% cho Căn Hộ",  IsActive = true, CreatedAt = seedDate, UpdatedAt = seedDate },
            new CommissionRule { RuleId = 5, PropertyTypeId = 4,    RuleName = "Lô Đất",                    Rate = 0.02m,  Description = "Hoa hồng 2% cho Lô Đất",    IsActive = true, CreatedAt = seedDate, UpdatedAt = seedDate }
        );
    }
}
