using CleanArch.Domain.Entities;
using CleanArch.Infra.Data.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CleanArch.Infra.Data.EntityConfigurations
{
    public class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
    {
        public void Configure(EntityTypeBuilder<Invoice> builder)
        {
            builder.HasKey(i => i.Id);

            builder.Property(i => i.UserId)
                .HasMaxLength(450)
                .IsRequired();

            builder.Property(i => i.SellerEmail)
                .HasMaxLength(256)
                .IsRequired();

            builder.Property(i => i.Total)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.HasIndex(i => i.CreatedAt);
            builder.HasIndex(i => new { i.UserId, i.CreatedAt });

            builder.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(i => i.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(i => i.InvoiceProducts)
                .WithOne(ip => ip.Invoice)
                .HasForeignKey(ip => ip.InvoiceId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
