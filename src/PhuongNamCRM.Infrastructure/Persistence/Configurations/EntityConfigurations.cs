using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PhuongNamCRM.Domain.Entities;

namespace PhuongNamCRM.Infrastructure.Persistence.Configurations;

// ─── Lookup Tables ────────────────────────────────────────────────────────────

public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("Roles");
        builder.HasKey(r => r.RoleId);
        builder.Property(r => r.RoleName).HasMaxLength(50).IsRequired();
        builder.Property(r => r.Description).HasMaxLength(200);
        builder.HasIndex(r => r.RoleName).IsUnique();
    }
}

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");
        builder.HasKey(u => u.UserId);
        builder.Property(u => u.FullName).HasMaxLength(150).IsRequired();
        builder.Property(u => u.Email).HasMaxLength(150).IsRequired();
        builder.Property(u => u.PasswordHash).HasMaxLength(255).IsRequired();
        builder.Property(u => u.PhoneNumber).HasMaxLength(20);
        builder.Property(u => u.AvatarUrl).HasMaxLength(500);
        builder.Property(u => u.RefreshToken).HasMaxLength(500);
        builder.HasIndex(u => u.Email).IsUnique();
        builder.HasOne(u => u.Role)
            .WithMany(r => r.Users)
            .HasForeignKey(u => u.RoleId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class PropertyTypeConfiguration : IEntityTypeConfiguration<PropertyType>
{
    public void Configure(EntityTypeBuilder<PropertyType> builder)
    {
        builder.ToTable("PropertyTypes");
        builder.HasKey(pt => pt.PropertyTypeId);
        builder.Property(pt => pt.TypeCode).HasMaxLength(10).IsRequired();
        builder.Property(pt => pt.TypeName).HasMaxLength(100).IsRequired();
        builder.HasIndex(pt => pt.TypeCode).IsUnique();
    }
}

public class ConstructionStatusConfiguration : IEntityTypeConfiguration<ConstructionStatus>
{
    public void Configure(EntityTypeBuilder<ConstructionStatus> builder)
    {
        builder.ToTable("ConstructionStatuses");
        builder.HasKey(cs => cs.StatusId);
        builder.Property(cs => cs.StatusCode).HasMaxLength(30).IsRequired();
        builder.Property(cs => cs.StatusName).HasMaxLength(100).IsRequired();
        builder.HasIndex(cs => cs.StatusCode).IsUnique();
    }
}

public class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> builder)
    {
        builder.ToTable("Projects");
        builder.HasKey(p => p.ProjectId);
        builder.Property(p => p.ProjectCode).HasMaxLength(20).IsRequired();
        builder.Property(p => p.ProjectName).HasMaxLength(200).IsRequired();
        builder.Property(p => p.Location).HasMaxLength(500);
        builder.Property(p => p.LegalStatus).HasMaxLength(200);
        builder.Property(p => p.TotalArea).HasColumnType("decimal(12,2)");
        builder.HasIndex(p => p.ProjectCode).IsUnique();
    }
}

public class SubdivisionConfiguration : IEntityTypeConfiguration<Subdivision>
{
    public void Configure(EntityTypeBuilder<Subdivision> builder)
    {
        builder.ToTable("Subdivisions");
        builder.HasKey(s => s.SubdivisionId);
        builder.Property(s => s.SubdivisionCode).HasMaxLength(20).IsRequired();
        builder.Property(s => s.SubdivisionName).HasMaxLength(150).IsRequired();
        builder.Property(s => s.Description).HasMaxLength(500);
        builder.HasOne(s => s.Project)
            .WithMany(p => p.Subdivisions)
            .HasForeignKey(s => s.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(s => new { s.ProjectId, s.SubdivisionCode }).IsUnique();
    }
}

public class LeadSourceConfiguration : IEntityTypeConfiguration<LeadSource>
{
    public void Configure(EntityTypeBuilder<LeadSource> builder)
    {
        builder.ToTable("LeadSources");
        builder.HasKey(ls => ls.SourceId);
        builder.Property(ls => ls.SourceName).HasMaxLength(100).IsRequired();
    }
}

// ─── Property ────────────────────────────────────────────────────────────────

public class PropertyConfiguration : IEntityTypeConfiguration<Property>
{
    public void Configure(EntityTypeBuilder<Property> builder)
    {
        builder.ToTable("Properties");
        builder.HasKey(p => p.PropertyId);

        builder.Property(p => p.TechnicalCode).HasMaxLength(50).IsRequired();
        builder.Property(p => p.CommercialCode).HasMaxLength(50);
        builder.Property(p => p.RoadName).HasMaxLength(150);
        builder.Property(p => p.Direction).HasMaxLength(50);
        builder.Property(p => p.LegalStatus).HasMaxLength(100);
        builder.Property(p => p.Notes).HasMaxLength(1000);
        
        // Căn hộ
        builder.Property(p => p.BuildingBlock).HasMaxLength(50);
        builder.Property(p => p.BalconyDirection).HasMaxLength(50);

        builder.Property(p => p.LandArea).HasColumnType("decimal(10,2)");
        builder.Property(p => p.FloorArea).HasColumnType("decimal(10,2)");
        builder.Property(p => p.Frontage).HasColumnType("decimal(8,2)");
        builder.Property(p => p.OfficialPrice).HasColumnType("decimal(18,0)");
        builder.Property(p => p.PriceRumorMin).HasColumnType("decimal(18,0)");
        builder.Property(p => p.PriceRumorMax).HasColumnType("decimal(18,0)");

        builder.Property(p => p.SaleStatus).HasConversion<string>().HasMaxLength(30);

        builder.HasOne(p => p.Subdivision)
            .WithMany(s => s.Properties)
            .HasForeignKey(p => p.SubdivisionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.PropertyType)
            .WithMany(pt => pt.Properties)
            .HasForeignKey(p => p.PropertyTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.ConstructionStatus)
            .WithMany(cs => cs.Properties)
            .HasForeignKey(p => p.ConstructionStatusId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(p => new { p.SubdivisionId, p.TechnicalCode }).IsUnique();
        builder.HasIndex(p => p.SaleStatus);
    }
}

public class PropertyStatusHistoryConfiguration : IEntityTypeConfiguration<PropertyStatusHistory>
{
    public void Configure(EntityTypeBuilder<PropertyStatusHistory> builder)
    {
        builder.ToTable("PropertyStatusHistories");
        builder.HasKey(h => h.HistoryId);
        builder.Property(h => h.OldStatus).HasMaxLength(30);
        builder.Property(h => h.NewStatus).HasMaxLength(30).IsRequired();
        builder.Property(h => h.Reason).HasMaxLength(500);
        builder.HasOne(h => h.Property)
            .WithMany(p => p.StatusHistory)
            .HasForeignKey(h => h.PropertyId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(h => h.ChangedByUser)
            .WithMany()
            .HasForeignKey(h => h.ChangedByUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

// ─── Customer ─────────────────────────────────────────────────────────────────

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers");
        builder.HasKey(c => c.CustomerId);

        builder.Property(c => c.FullName).HasMaxLength(150).IsRequired();
        builder.Property(c => c.PhoneNumber).HasMaxLength(20).IsRequired();
        builder.Property(c => c.Email).HasMaxLength(150);
        builder.Property(c => c.IdentityNumber).HasMaxLength(30);
        builder.Property(c => c.Address).HasMaxLength(500);
        builder.Property(c => c.TaxCode).HasMaxLength(20);
        builder.Property(c => c.InterestedAreas).HasMaxLength(500);
        builder.Property(c => c.Notes).HasMaxLength(2000);
        builder.Property(c => c.BudgetMin).HasColumnType("decimal(18,0)");
        builder.Property(c => c.BudgetMax).HasColumnType("decimal(18,0)");
        builder.Property(c => c.LeadStatus).HasConversion<string>().HasMaxLength(30);
        builder.Property(c => c.Priority).HasConversion<int>();

        builder.HasOne(c => c.AssignedSales)
            .WithMany(u => u.AssignedCustomers)
            .HasForeignKey(c => c.AssignedSalesId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(c => c.LeadSource)
            .WithMany(ls => ls.Customers)
            .HasForeignKey(c => c.LeadSourceId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(c => c.PhoneNumber);
        builder.HasIndex(c => c.AssignedSalesId);
    }
}

public class CustomerActivityConfiguration : IEntityTypeConfiguration<CustomerActivity>
{
    public void Configure(EntityTypeBuilder<CustomerActivity> builder)
    {
        builder.ToTable("CustomerActivities");
        builder.HasKey(a => a.ActivityId);
        builder.Property(a => a.ActivityType).HasConversion<string>().HasMaxLength(30);
        builder.Property(a => a.Subject).HasMaxLength(200);
        builder.Property(a => a.Description).HasMaxLength(2000);
        builder.Property(a => a.Outcome).HasMaxLength(500);
        builder.Property(a => a.NextAction).HasMaxLength(500);
        builder.HasOne(a => a.Customer)
            .WithMany(c => c.Activities)
            .HasForeignKey(a => a.CustomerId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(a => a.SalesUser)
            .WithMany()
            .HasForeignKey(a => a.SalesUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

// ─── Transaction ──────────────────────────────────────────────────────────────

public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.ToTable("Transactions");
        builder.HasKey(t => t.TransactionId);

        builder.Property(t => t.AgreedPrice).HasColumnType("decimal(18,0)").IsRequired();
        builder.Property(t => t.DiscountAmount).HasColumnType("decimal(18,0)");
        builder.Property(t => t.Status).HasConversion<string>().HasMaxLength(30);
        builder.Property(t => t.Notes).HasMaxLength(2000);
        builder.Property(t => t.ContractNumber).HasMaxLength(100);
        builder.Property(t => t.CoSalesSplitPercentage).HasColumnType("decimal(5,4)");
        builder.Ignore(t => t.FinalPrice);  // Computed, not mapped

        builder.HasOne(t => t.Property)
            .WithMany(p => p.Transactions)
            .HasForeignKey(t => t.PropertyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(t => t.Customer)
            .WithMany(c => c.Transactions)
            .HasForeignKey(t => t.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(t => t.SalesUser)
            .WithMany(u => u.Transactions)
            .HasForeignKey(t => t.SalesUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(t => t.ApprovedByUser)
            .WithMany()
            .HasForeignKey(t => t.ApprovedByUserId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(t => t.DiscountPolicy)
            .WithMany()
            .HasForeignKey(t => t.DiscountPolicyId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(t => t.Commissions)
            .WithOne(c => c.Transaction)
            .HasForeignKey(c => c.TransactionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class PaymentScheduleConfiguration : IEntityTypeConfiguration<PaymentSchedule>
{
    public void Configure(EntityTypeBuilder<PaymentSchedule> builder)
    {
        builder.ToTable("PaymentSchedules");
        builder.HasKey(ps => ps.ScheduleId);
        builder.Property(ps => ps.Description).HasMaxLength(500);
        builder.Property(ps => ps.Percentage).HasColumnType("decimal(5,2)");
        builder.Property(ps => ps.Amount).HasColumnType("decimal(18,0)").IsRequired();
        builder.Property(ps => ps.PaidAmount).HasColumnType("decimal(18,0)");
        builder.Property(ps => ps.PaymentMethod).HasMaxLength(30);
        builder.Property(ps => ps.Status).HasMaxLength(30);
        builder.HasOne(ps => ps.Transaction)
            .WithMany(t => t.PaymentSchedules)
            .HasForeignKey(ps => ps.TransactionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class DiscountPolicyConfiguration : IEntityTypeConfiguration<DiscountPolicy>
{
    public void Configure(EntityTypeBuilder<DiscountPolicy> builder)
    {
        builder.ToTable("DiscountPolicies");
        builder.HasKey(dp => dp.PolicyId);
        builder.Property(dp => dp.PolicyName).HasMaxLength(200).IsRequired();
        builder.Property(dp => dp.DiscountType).HasMaxLength(20);
        builder.Property(dp => dp.DiscountValue).HasColumnType("decimal(10,4)").IsRequired();
        builder.Property(dp => dp.Condition).HasMaxLength(500);
    }
}

public class CommissionConfiguration : IEntityTypeConfiguration<Commission>
{
    public void Configure(EntityTypeBuilder<Commission> builder)
    {
        builder.ToTable("Commissions");
        builder.HasKey(c => c.CommissionId);
        builder.Property(c => c.CommissionRate).HasColumnType("decimal(5,4)").IsRequired();
        builder.Property(c => c.CommissionAmount).HasColumnType("decimal(18,0)").IsRequired();
        builder.Property(c => c.Status).HasMaxLength(30);
        builder.HasOne(c => c.SalesUser)
            .WithMany()
            .HasForeignKey(c => c.SalesUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

// ─── Campaign ─────────────────────────────────────────────────────────────────

public class CampaignConfiguration : IEntityTypeConfiguration<Campaign>
{
    public void Configure(EntityTypeBuilder<Campaign> builder)
    {
        builder.ToTable("Campaigns");
        builder.HasKey(c => c.CampaignId);
        builder.Property(c => c.Name).HasMaxLength(200).IsRequired();
        builder.Property(c => c.Description).HasMaxLength(1000);
        builder.Property(c => c.Channel).HasMaxLength(100).IsRequired();
        builder.Property(c => c.Budget).HasColumnType("decimal(18,0)");
        builder.Property(c => c.Spent).HasColumnType("decimal(18,0)");
        builder.Property(c => c.Status).HasConversion<string>().HasMaxLength(30);
        builder.HasOne(c => c.CreatedByUser)
            .WithMany()
            .HasForeignKey(c => c.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(c => c.Status);
        builder.HasIndex(c => c.Channel);
    }
}

public class CampaignLeadConfiguration : IEntityTypeConfiguration<CampaignLead>
{
    public void Configure(EntityTypeBuilder<CampaignLead> builder)
    {
        builder.ToTable("CampaignLeads");
        builder.HasKey(cl => cl.CampaignLeadId);
        builder.Property(cl => cl.Note).HasMaxLength(500);
        builder.HasOne(cl => cl.Campaign)
            .WithMany(c => c.CampaignLeads)
            .HasForeignKey(cl => cl.CampaignId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(cl => cl.Customer)
            .WithMany()
            .HasForeignKey(cl => cl.CustomerId)
            .OnDelete(DeleteBehavior.Cascade);
        // Unique: mỗi khách hàng chỉ xuất hiện 1 lần trong 1 chiến dịch
        builder.HasIndex(cl => new { cl.CampaignId, cl.CustomerId }).IsUnique();
    }
}

public class CommissionRuleConfiguration : IEntityTypeConfiguration<CommissionRule>
{
    public void Configure(EntityTypeBuilder<CommissionRule> builder)
    {
        builder.ToTable("CommissionRules");
        builder.HasKey(r => r.RuleId);
        builder.Property(r => r.RuleName).HasMaxLength(100).IsRequired();
        builder.Property(r => r.Rate).HasColumnType("decimal(5,4)").IsRequired();
        builder.Property(r => r.MinTransactionValue).HasColumnType("decimal(18,0)");
        builder.Property(r => r.Description).HasMaxLength(300);
        // Mỗi PropertyType chỉ có 1 rule active (nullable cho default)
        builder.HasIndex(r => r.PropertyTypeId);
        builder.HasOne(r => r.PropertyType)
            .WithMany()
            .HasForeignKey(r => r.PropertyTypeId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
