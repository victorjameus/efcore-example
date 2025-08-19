using Example.EFCore.Domain.Entities;

namespace Example.EFCore.Infrastructure.Contexts.Configuration
{
    public class ProductoConfig : IEntityTypeConfiguration<Producto>
    {
        public void Configure(EntityTypeBuilder<Producto> b)
        {
            b.ToTable("Productos");
            b.Property(x => x.Nombre).HasMaxLength(150).IsRequired();
            b.Property(x => x.Descripcion).HasMaxLength(500);

            b.HasOne(x => x.Pasillo)
             .WithMany(p => p.Productos)
             .HasForeignKey(x => x.PasilloId)
             .OnDelete(DeleteBehavior.Restrict);

            b.HasIndex(x => new { x.Nombre, x.PasilloId }).IsUnique(false);
        }
    }
}
