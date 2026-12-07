namespace FacturasAutomaticas.DTOs
{
    public class ARCAFacturaItem
    {
        public string Descripcion { get; set; }
    = string.Empty;

        public decimal Cantidad { get; set; }

        public decimal PrecioUnitario { get; set; }

        public decimal ImporteBonificacion { get; set; }

        public int UnidadMedida { get; set; }

        public decimal ImporteItems =>
    (Cantidad * PrecioUnitario) - ImporteBonificacion;
    }
}
