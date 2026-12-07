namespace FacturasAutomaticas.DTOs
{
    public class ItemRequest
    {
        public string Descripcion { get; set; } = "";

        public int Cantidad { get; set; }

        public decimal Precio { get; set; }
    }
}
