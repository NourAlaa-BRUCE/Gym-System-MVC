using C48GYM_System_FrontRepo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace C48GYM_System_FrontRepo.Configurations
{
    public class TrainerConfiguration : IEntityTypeConfiguration<Trainer>
    {
        public void Configure(EntityTypeBuilder<Trainer> builder)
        {
            builder.ToTable("Trainers");

            builder.HasKey(t => t.Id);

            builder.Property(t => t.Name)
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnType("varchar(50)");

            builder.Property(t => t.Email)
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnType("varchar(100)");

            builder.HasIndex(t => t.Email).IsUnique();

            builder.Property(t => t.Phone)
                .IsRequired()
                .HasMaxLength(11)
                .HasColumnType("varchar(11)");

            builder.HasIndex(t => t.Phone).IsUnique();

            builder.Property(t => t.HireDate)
                .HasDefaultValueSql("GETDATE()");

            builder.Property(t => t.Specialties)
                .IsRequired();

            builder.OwnsOne(t => t.Address, address =>
            {
                address.Property(a => a.BuildingNumber)
                    .HasColumnName("Address_BuildingNumber");

                address.Property(a => a.Street)
                    .HasColumnName("Address_Street");

                address.Property(a => a.City)
                    .HasColumnName("Address_City");
            });

            builder.HasMany(t => t.Sessions)
                .WithOne(s => s.Trainer)
                .HasForeignKey(s => s.TrainerId);
        }
    }
}
