namespace Example.EFCore.Domain.Entities
{
    public class Producto
    {
        public int Id { get; set; }
        public required string Nombre { get; set; }
        public string? Descripcion { get; set; }

        public int PasilloId { get; set; }
        public Pasillo? Pasillo { get; set; }
        public Stock? Stock { get; set; }
    }
}
