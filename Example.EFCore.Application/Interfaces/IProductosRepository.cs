using Example.EFCore.Application.Dtos;

namespace Example.EFCore.Application.Interfaces
{
    public interface IProductosRepository
    {
        public Task<IReadOnlyList<ProductoDto>> GetAllAsync(CancellationToken ct);
        public Task<ProductoDto?> GetByProductoIdAsync(int id, CancellationToken ct);
        public Task<ProductoDto> CrearAsync(ProductoCreateDto dto, CancellationToken ct);
        public Task<bool> UpdateStockAsync(int productoId, int cantidad, decimal precio, CancellationToken ct);
        public Task<bool> DeleteProductoAsync(int productoId, CancellationToken ct);
    }
}
