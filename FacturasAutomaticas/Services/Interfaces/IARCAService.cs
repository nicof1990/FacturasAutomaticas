using FacturasAutomaticas.DTOs;

namespace FacturasAutomaticas.Services.Interfaces
{
    public interface IARCAService
    {
        Task<ComprobanteEmitidaResponse>EmitirFactura(ARCAFacturaRequest request);
        Task<long>ObtenerUltimoComprobante(int puntoVenta, int tipoComprobante);
    }
}
