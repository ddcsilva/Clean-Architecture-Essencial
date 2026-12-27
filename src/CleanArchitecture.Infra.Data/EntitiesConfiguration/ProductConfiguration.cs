using CleanArchitecture.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CleanArchitecture.Infra.Data.EntitiesConfiguration
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasKey(t => t.Id);
            builder.Property(p => p.Name).HasMaxLength(100).IsRequired();
            builder.Property(p => p.Description).HasMaxLength(200).IsRequired();

            builder.Property(p => p.Price).HasPrecision(10, 2);
            builder.HasData(
                new Product(1, "Caneta técnica", "Caneta preta de ponta fina, 0,5 mm.", 14.90m, 48, "pen") { CategoryId = 1 },
                new Product(2, "Caderno pontilhado", "Capa dura azul e 96 folhas em formato A5.", 39.90m, 15, "notebook") { CategoryId = 1 },
                new Product(3, "Garrafa térmica", "Garrafa de aço inox com capacidade de 500 ml.", 89.00m, 3, "bottle") { CategoryId = 3 },
                new Product(4, "Mouse sem fio", "Mouse óptico com conexão Bluetooth e clique silencioso.", 129.90m, 24, "mouse") { CategoryId = 2 },
                new Product(5, "Mochila urbana", "Mochila de 20 litros com espaço para notebook.", 219.00m, 0, "bag") { CategoryId = 3 },
                new Product(6, "Caderno espiral", "Capa terracota e 120 folhas pautadas.", 32.50m, 36, "journal") { CategoryId = 1 },
                new Product(7, "Câmera instantânea", "Câmera analógica compacta com flash integrado.", 549.00m, 4, "camera") { CategoryId = 2 },
                new Product(8, "Fone de ouvido", "Fone Bluetooth com cancelamento de ruído e estojo.", 349.90m, 18, "headphones") { CategoryId = 2 });

            builder.HasOne(e => e.Category).WithMany(e => e.Products)
                .HasForeignKey(e => e.CategoryId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
