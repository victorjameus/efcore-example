namespace Example.EFCore.Domain.Entities
{
    public class Pasillo
    {
        public int Id { get; set; }
        public required string Nombre { get; set; }
        public ICollection<Producto> Productos { get; set; } = [];
    }
}
