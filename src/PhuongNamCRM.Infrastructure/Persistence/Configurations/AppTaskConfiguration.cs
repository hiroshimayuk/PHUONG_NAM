using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PhuongNamCRM.Domain.Entities;

namespace PhuongNamCRM.Infrastructure.Persistence.Configurations;

public class AppTaskConfiguration : IEntityTypeConfiguration<AppTask>
{
    public void Configure(EntityTypeBuilder<AppTask> builder)
    {
        builder.ToTable("AppTasks");

        builder.HasKey(t => t.TaskId);

        builder.Property(t => t.Title).IsRequired().HasMaxLength(255);
        builder.Property(t => t.Description).HasMaxLength(1000);

        builder.HasOne(t => t.AssignedUser)
            .WithMany()
            .HasForeignKey(t => t.AssignedUserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(t => t.RelatedCustomer)
            .WithMany()
            .HasForeignKey(t => t.RelatedCustomerId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
