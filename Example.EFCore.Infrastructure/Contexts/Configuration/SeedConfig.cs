using Example.EFCore.Domain.Entities;

namespace Example.EFCore.Infrastructure.Contexts.Configuration
{
    public class SeedConfig : IEntityTypeConfiguration<Pasillo>, IEntityTypeConfiguration<Producto>, IEntityTypeConfiguration<Stock>
    {
        public void Configure(EntityTypeBuilder<Pasillo> b)
        {
            b.HasData(
                new Pasillo { Id = 1, Nombre = "Panadería" },
                new Pasillo { Id = 2, Nombre = "Congelados" },
                new Pasillo { Id = 3, Nombre = "Snacks" }
            );
        }

        public void Configure(EntityTypeBuilder<Producto> b)
        {
            b.HasData(
                new Producto { Id = 1, Nombre = "Pan Marraqueta", Descripcion = "Pan tradicional chileno", PasilloId = 1 },
                new Producto { Id = 2, Nombre = "Helado Vainilla", Descripcion = "1L", PasilloId = 2 },
                new Producto { Id = 3, Nombre = "Papas Fritas", Descripcion = "Bolsa 200g", PasilloId = 3 }
            );
        }

        public void Configure(EntityTypeBuilder<Stock> b)
        {
            b.HasData(
                new Stock { Id = 1, ProductoId = 1, Cantidad = 100, Precio = 1_000m },
                new Stock { Id = 2, ProductoId = 2, Cantidad = 50, Precio = 3_500m },
                new Stock { Id = 3, ProductoId = 3, Cantidad = 200, Precio = 1_800m }
            );
        }
    }
}
