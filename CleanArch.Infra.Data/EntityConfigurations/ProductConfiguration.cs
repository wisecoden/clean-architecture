using CleanArch.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CleanArch.Infra.Data.EntityConfigurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Property(p => p.Name)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(p => p.Description)
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(p => p.Price)
                .HasPrecision(10, 2)
                .IsRequired();

            builder.HasIndex(p => p.Name);

            builder.HasData(
                new Product(1, "Caderno Universitário", "Caderno Espiral Capa Dura 200 Folhas", 18.90m),
                new Product(2, "Caneta Esferográfica Azul", "Caneta ponta fina 0.7mm", 3.50m),
                new Product(3, "Borracha Branca", "Borracha macia com cinta plástica", 2.50m),
                new Product(4, "Chave Phillips 1/4x6", "Chave de fenda cruzada em aço cromo-vanádio", 24.90m)
            );
        }
    }
}
