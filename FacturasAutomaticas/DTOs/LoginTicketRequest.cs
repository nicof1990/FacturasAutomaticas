namespace FacturasAutomaticas.DTOs
{
    public class LoginTicketRequest
    {
        public string UniqueId { get; set; }
    = string.Empty;

        public DateTime GenerationTime
        {
            get;
            set;
        }

        public DateTime ExpirationTime
        {
            get;
            set;
        }

        public string Service { get; set; }
            = "wsmtxca";
    }
}
