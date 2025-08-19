namespace Example.EFCore.Application.Dtos
{
    public record ProductoDto(int Id, string Nombre, string? Descripcion, int pasilloId, string? Pasillo, int Cantidad, decimal Precio);
}
