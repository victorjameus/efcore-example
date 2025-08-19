using Example.EFCore.Domain.Entities;

namespace Example.EFCore.Infrastructure.Contexts.Configuration
{
    public class StockConfig : IEntityTypeConfiguration<Stock>
    {
        public void Configure(EntityTypeBuilder<Stock> b)
        {
            b.ToTable("Stocks");
            b.Property(x => x.Precio).HasPrecision(18, 2);

            b.HasOne(s => s.Producto)
             .WithOne(p => p.Stock)
             .HasForeignKey<Stock>(s => s.ProductoId)
             .OnDelete(DeleteBehavior.Cascade);

            b.HasIndex(x => x.ProductoId).IsUnique();
        }
    }
}
