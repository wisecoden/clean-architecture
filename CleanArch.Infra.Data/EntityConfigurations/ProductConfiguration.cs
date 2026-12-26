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
                new Product
                {
                    Id = 1,
                    Name = "Caderno Universitário",
                    Description = "Caderno Espiral Capa Dura 200 Folhas",
                    Price = 18.90m
                },
                new Product
                {
                    Id = 2,
                    Name = "Caneta Esferográfica Azul",
                    Description = "Caneta ponta fina 0.7mm",
                    Price = 3.50m
                },
                new Product
                {
                    Id = 3,
                    Name = "Borracha Branca",
                    Description = "Borracha macia com cinta plástica",
                    Price = 2.50m
                },
                new Product
                {
                    Id = 4,
                    Name = "Chave Phillips 1/4x6",
                    Description = "Chave de fenda cruzada em aço cromo-vanádio",
                    Price = 24.90m
                }
            );
        }
    }
}
