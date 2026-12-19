using C48GYM_System_FrontRepo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace C48GYM_System_FrontRepo.Configurations
{
    public class SessionConfiguration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.ToTable("Sessions", table =>
            {
                table.HasCheckConstraint(
                    "CK_Sessions_Capacity",
                    "[Capacity] BETWEEN 1 AND 25"
                );

                table.HasCheckConstraint(
                    "CK_Sessions_EndDate",
                    "[EndDate] > [StartDate]"
                );
            });

            builder.HasKey(s => s.Id);

            builder.HasOne(s => s.Trainer)
                .WithMany(t => t.Sessions)
                .HasForeignKey(s => s.TrainerId);
        }
    }
}
