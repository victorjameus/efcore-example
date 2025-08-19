namespace Example.EFCore.Domain.Entities
{
    public class Stock
    {
        public int Id { get; set; }
        public int ProductoId { get; set; }
        public Producto? Producto { get; set; }

        public int Cantidad { get; set; }
        public decimal Precio { get; set; }
    }
}
