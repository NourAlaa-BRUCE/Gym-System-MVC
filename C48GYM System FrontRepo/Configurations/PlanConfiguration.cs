using C48GYM_System_FrontRepo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace C48GYM_System_FrontRepo.Configurations
{
    public class PlanConfiguration : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.ToTable("Plans", table =>
            {
                table.HasCheckConstraint(
                    "CK_Plans_DurationDays",
                    "[DurationDays] BETWEEN 1 AND 365"
                );
            });

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Name)
                .IsRequired();

            builder.Property(p => p.Price)
                .HasPrecision(10, 2);

            builder.HasMany(p => p.Memberships)
                .WithOne(m => m.Plan)
                .HasForeignKey(m => m.PlanId);
        }
    }
}
