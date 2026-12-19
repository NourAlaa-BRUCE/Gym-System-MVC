using C48GYM_System_FrontRepo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace C48GYM_System_FrontRepo.Configurations
{
    public class MemberConfiguration : IEntityTypeConfiguration<Member>
    {
        public void Configure(EntityTypeBuilder<Member> builder)
        {
            builder.ToTable("Members");

            builder.HasKey(m => m.Id);

            builder.Property(m => m.Name)
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnType("varchar(50)");

            builder.Property(m => m.Email)
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnType("varchar(100)");

            builder.HasIndex(m => m.Email).IsUnique();

            builder.Property(m => m.Phone)
                .IsRequired()
                .HasMaxLength(11)
                .HasColumnType("varchar(11)");

            builder.HasIndex(m => m.Phone).IsUnique();

            builder.Property(m => m.JoinDate)
                .HasDefaultValueSql("GETDATE()");

            builder.OwnsOne(m => m.Address, address =>
            {
                address.Property(a => a.BuildingNumber)
                    .HasColumnName("Address_BuildingNumber");

                address.Property(a => a.Street)
                    .HasColumnName("Address_Street");

                address.Property(a => a.City)
                    .HasColumnName("Address_City");
            });

            builder.HasMany(m => m.Memberships)
                .WithOne(m => m.Member)
                .HasForeignKey(m => m.MemberId);
        }
    }
}
