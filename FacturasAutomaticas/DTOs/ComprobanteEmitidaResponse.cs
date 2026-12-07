namespace FacturasAutomaticas.DTOs
{
    public class ComprobanteEmitidaResponse
    {
        public bool Exito { get; set; }

        public long NumeroComprobante { get; set; }

        public long Cae { get; set; }

        public DateTime? VencimientoCae { get; set; }

        public string? Error { get; set; }

        public decimal Total { get; set; }

        public decimal Iva { get; set; }
    }
}
