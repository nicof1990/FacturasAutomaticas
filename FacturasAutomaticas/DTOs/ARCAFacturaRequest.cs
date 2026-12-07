namespace FacturasAutomaticas.DTOs
{
    public class ARCAFacturaRequest
    {
        public int DocTipo { get; set; }

        public long DocNro { get; set; }

        public decimal ImpTotal { get; set; }

        public decimal ImpNeto { get; set; }

        public decimal ImpIva { get; set; }
        public long NumeroComprobante { get; set; }
        public int PuntoVenta { get; set; }

        public int TipoComprobante { get; set; }

        public DateTime FechaComprobante { get; set; }
        public List<ARCAFacturaItem> Items { get; set; } = new();
    }
}
