namespace FacturasAutomaticas.Models
{
    public static class CertificadoStore
    {
        public static byte[]? PfxBytes
        {
            get;
            set;
        }

        public static Boolean EsProduccion
        {
            get;
            set;
        } = false;
    }
}
