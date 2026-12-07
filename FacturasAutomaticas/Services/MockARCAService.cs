using FacturasAutomaticas.DTOs;
using FacturasAutomaticas.Services.Interfaces;

namespace FacturasAutomaticas.Interfaces
{
    public class MockARCAService: IARCAService
    {
        public async Task<ComprobanteEmitidaResponse>
            EmitirFactura(
                ARCAFacturaRequest request)
        {
            await Task.Delay(1000);

            long numeroFactura = 55555;

            //var cae = request

            return new ComprobanteEmitidaResponse
            {
                Exito = true,
                NumeroComprobante = numeroFactura,
                //Cae = cae,
                VencimientoCae =
                    DateTime.Today.AddDays(10)
            };
        }

        public Task<long>ObtenerUltimoComprobante(int puntoVenta, int tipoComprobante)
        {
            return Task.FromResult(24L);
        }
    }
}
