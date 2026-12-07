using FacturasAutomaticas.DTOs;

namespace FacturasAutomaticas.Services.Interfaces
{
    public interface IInvoiceService
    {
        Task<ComprobanteEmitidaResponse>
    EmitirFactura(
        EmitirFacturaRequest request);
    }
}
