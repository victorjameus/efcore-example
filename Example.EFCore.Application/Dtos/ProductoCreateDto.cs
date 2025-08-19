namespace Example.EFCore.Application.Dtos
{
    public record ProductoCreateDto(string Nombre, string? Descripcion, int PasilloId, int Cantidad, decimal Precio);
}
