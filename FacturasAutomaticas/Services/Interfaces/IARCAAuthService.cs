using System.Security.Cryptography.X509Certificates;

namespace FacturasAutomaticas.Services.Interfaces
{
    public interface IARCAAuthService
    {
        Task<DTOs.LoginTicketResponse> ObtenerTokenYSign();
        X509Certificate2 CargarCertificado();

        string GenerarTraXml();
    }
}
