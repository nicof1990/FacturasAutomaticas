namespace FacturasAutomaticas.DTOs
{
    public class LoginTicketResponse
    {
        public string Token { get; set; }
    = string.Empty;

        public string Sign { get; set; }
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
    }
}
