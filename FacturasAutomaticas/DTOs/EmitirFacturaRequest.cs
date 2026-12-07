namespace FacturasAutomaticas.DTOs
{
    public class EmitirFacturaRequest
    {
        public string Cliente { get; set; } = "";

        public string TipoDocumento { get; set; } = "";

        public string NumeroDocumento { get; set; } = "";

        public List<ItemRequest> Items { get; set; }
            = new();
    }
}
