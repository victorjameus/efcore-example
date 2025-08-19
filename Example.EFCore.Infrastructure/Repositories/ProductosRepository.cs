using Example.EFCore.Application.Dtos;
using Example.EFCore.Application.Interfaces;
using Example.EFCore.Domain.Entities;
using Example.EFCore.Infrastructure.Contexts;

namespace Example.EFCore.Infrastructure.Repositories
{
    public sealed class ProductosRepository(AppDbContext db) : IProductosRepository
    {
        /***
        * Evitar utilizar "Include" -> Aumenta consumo de memoria

            - Usar cuando necesitas la entidad completa, para retornarla, navegar entre las relaciones o modificarla para un futuro SaveChanges()
              para estos casos utilizar AsSplitQuery().
            - No usar cuando proyectas la respuesta a un DTO, EF hace automaticamente los JOIN navegando las propiedades con select, where, orderBy, etc.

        * AsNoTracking() -> Reduce costo en CPU y memoria

            - Sin .AsNoTracking() → EF Core gasta CPU y memoria manteniendo esas copias, incluso si nunca vas a actualizar esas entidades.
            - Con .AsNoTracking() → EF Core construye el objeto y te lo da, pero no lo sigue; no guarda snapshot y no hay costo de tracking.

        * AsSplitQuery() -> Reduce costo en memoría.

            - Sin .AsSplitQuery() → EF Core ejecuta un solo SQL con todos los JOIN (1 round-trip a la BD)
            - Con .AsSplitQuery() → EF Core ejecuta una consulta por cada Include y arma los objetos en memoria. (N round-trip a la BD por cada Include)
         */

        public async Task<IReadOnlyList<ProductoDto>> GetAllAsync(CancellationToken ct)
        {
            var productosNoOptimizados = await db.Productos
                .Include(p => p.Pasillo)
                .Include(p => p.Stock)
                .OrderBy(p => p.Pasillo!.Id)
                .Select(p => new ProductoDto(
                    p.Id,
                    p.Nombre,
                    p.Descripcion,
                    p.Pasillo!.Id,
                    p.Pasillo!.Nombre,
                    p.Stock!.Cantidad,
                    p.Stock!.Precio
                ))
                .ToListAsync(ct);

            var productosOptimizados = await db.Productos
                .TagWith(nameof(GetAllAsync))
                .AsNoTracking()
                .AsSplitQuery()
                .Include(p => p.Pasillo)
                .Include(p => p.Stock)
                .OrderBy(p => p.Pasillo!.Id)
                .Select(p => new ProductoDto(
                    p.Id,
                    p.Nombre,
                    p.Descripcion,
                    p.Pasillo!.Id,
                    p.Pasillo!.Nombre,
                    p.Stock!.Cantidad,
                    p.Stock!.Precio
                ))
                .ToListAsync(ct);

            var productos = await db.Productos
                .TagWith(nameof(GetAllAsync))
                .AsNoTracking()
                .OrderBy(p => p.Pasillo!.Id)
                .Select(p => new ProductoDto(
                    p.Id,
                    p.Nombre,
                    p.Descripcion,
                    p.Pasillo!.Id,
                    p.Pasillo!.Nombre,
                    p.Stock!.Cantidad,
                    p.Stock!.Precio
                ))
                .ToListAsync(ct);

            return productos;
        }

        public async Task<ProductoDto?> GetByProductoIdAsync(int id, CancellationToken ct)
        {
            var productosNoOptimizados = await db.Productos
                .Include(p => p.Pasillo)
                .Include(p => p.Stock)
                .Where(p => p.Id == id)
                .Select(p => new ProductoDto(
                    p.Id,
                    p.Nombre,
                    p.Descripcion,
                    p.Pasillo!.Id,
                    p.Pasillo!.Nombre,
                    p.Stock!.Cantidad,
                    p.Stock!.Precio
                ))
                .SingleOrDefaultAsync(ct);

            var productoOptimizado = await db.Productos
                .TagWith(nameof(GetByProductoIdAsync))
                .AsNoTracking()
                .AsSplitQuery()
                .Include(p => p.Pasillo)
                .Include(p => p.Stock)
                .Where(p => p.Id == id)
                .Select(p => new ProductoDto(
                    p.Id,
                    p.Nombre,
                    p.Descripcion,
                    p.Pasillo!.Id,
                    p.Pasillo!.Nombre,
                    p.Stock!.Cantidad,
                    p.Stock!.Precio
                ))
                .SingleOrDefaultAsync(ct);

            var producto = await db.Productos
                .TagWith(nameof(GetByProductoIdAsync))
                .AsNoTracking()
                .Where(p => p.Id == id)
                .Select(p => new ProductoDto(
                    p.Id,
                    p.Nombre,
                    p.Descripcion,
                    p.Pasillo!.Id,
                    p.Pasillo!.Nombre,
                    p.Stock!.Cantidad,
                    p.Stock!.Precio
                ))
                .SingleOrDefaultAsync(ct);

            return producto;
        }

        public async Task<ProductoDto> CrearAsync(ProductoCreateDto dto, CancellationToken ct)
        {
            /***
             * Realizar validación simple de datos antes de un INSERT, UPDATE, DELETE.

                - EF Core intentará guardar igual y la base devolverá un error de clave foránea.
                - Esto genera:
                    > Un error más costoso (porque ocurre después de preparar todo el insert).
                    > Un mensaje genérico que puede no ser amigable.
             */
            bool existe = await db.Productos
                .AsNoTracking()
                .AnyAsync(p => p.Nombre == dto.Nombre && p.PasilloId == dto.PasilloId, ct);

            if (existe)
            {
                throw new InvalidOperationException("Ya existe un producto con ese nombre en este pasillo.");
            }

            var producto = new Producto
            {
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion,
                PasilloId = dto.PasilloId,
                Stock = new Stock { Cantidad = dto.Cantidad, Precio = dto.Precio }
            };

            var prod = db.Productos.Add(producto);
            await db.SaveChangesAsync(ct);

            var pasillo = await db.Pasillos
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == dto.PasilloId, cancellationToken: ct);

            /***
             * ChangeTracker.Clear()

                - Limpia los estados de las entidades guardadas en el DBContext.
                - En caso de guardados masivos, evita que EF tenga que revisar los guardados enteriormente.
                - Usar si ya no usaras la entidad nuevamente en el ciclo de vida de este flujo.
             */
            db.ChangeTracker.Clear();

            return new ProductoDto(
                producto.Id,
                producto.Nombre,
                producto.Descripcion,
                pasillo is null ? default : pasillo.Id,
                pasillo is null ? string.Empty : pasillo.Nombre,
                producto.Stock!.Cantidad,
                producto.Stock.Precio
            );
        }

        public async Task<bool> UpdateStockAsync(int productoId, int cantidad, decimal precio, CancellationToken ct)
        {
            /***
             * Realizar validación simple de datos antes de un INSERT, UPDATE, DELETE.

                - EF Core intentará guardar igual y la base devolverá un error de clave foránea.
                - Esto genera:
                    > Un error más costoso (porque ocurre después de preparar todo el insert).
                    > Un mensaje genérico que puede no ser amigable.
             */
            bool existe = await db.Productos
                .AsNoTracking()
                .AnyAsync(p => p.Id == productoId, cancellationToken: ct);

            if (!existe)
            {
                return false;
            }

            /***
             * Realizar Update con ExecuteUpdateAsync() y no con SaveChangesAsync()

                - 1 round-trip a la BD
                - Sin materializar entidades, por ende utiliza menos CPU y memoria.
                - Devuelve el recuento afectado
             */
            var filas = await db.Stocks
                .TagWith(nameof(UpdateStockAsync))
                .Where(s => s.ProductoId == productoId)
                .ExecuteUpdateAsync(s => s
                .SetProperty(x => x.Cantidad, cantidad)
                .SetProperty(x => x.Precio, precio), ct);

            return filas > 0;
        }

        public async Task<bool> DeleteProductoAsync(int productoId, CancellationToken ct)
        {
            /***
             * Realizar validación simple de datos antes de un INSERT, UPDATE, DELETE.

                - EF Core intentará guardar igual y la base devolverá un error de clave foránea.
                - Esto genera:
                    > Un error más costoso (porque ocurre después de preparar todo el insert).
                    > Un mensaje genérico que puede no ser amigable.
             */
            bool existe = await db.Productos
                .AsNoTracking()
                .AnyAsync(p => p.Id == productoId, ct);

            if (!existe)
            {
                return false;
            }

            /***
             * Realizar Delete con ExecuteDeleteAsync() y no con Remove() - SaveChangesAsync()

                - 1 round-trip a la BD
                - Sin materializar entidades, por ende utiliza menos CPU y memoria.
                - Devuelve el recuento afectado
             */
            int filas = await db.Productos
                .TagWith(nameof(DeleteProductoAsync))
                .Where(p => p.Id == productoId)
                .ExecuteDeleteAsync(ct);

            return filas > 0;
        }
    }
}
