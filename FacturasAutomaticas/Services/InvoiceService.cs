using FacturasAutomaticas.DTOs;
using FacturasAutomaticas.Services.Interfaces;

namespace FacturasAutomaticas.Interfaces
{
    public class InvoiceService: IInvoiceService
    {
        private readonly IARCAService _arca;

        public InvoiceService(
                IARCAService arca)
        {
            _arca = arca;
        }

        public async Task<ComprobanteEmitidaResponse>
            EmitirFactura(
                EmitirFacturaRequest request)
        {
            // reglas de negocio
            if (!request.Items.Any())
            {
                throw new Exception(
                    "La factura debe tener al menos un item");
            }

            if (
                request.Items.Any(
                    x => x.Cantidad <= 0))
            {
                throw new Exception(
                    "Cantidad inválida");
            }

            if (
                request.Items.Any(
                    x => x.Precio <= 0))
            {
                throw new Exception(
                    "Precio inválido");
            }

            if (
                request.Items.Any(
                    x => string.IsNullOrWhiteSpace(
                        x.Descripcion)))
            {
                throw new Exception(
                    "Descripción obligatoria");
            }

            long ultimoComprobante =
                await _arca.ObtenerUltimoComprobante(
                        ARCAConstants.PuntoVenta,
                        ARCAConstants.FacturaB);

            long siguienteComprobante =
                ultimoComprobante + 1;

            var arcaItems =
                request.Items
                    .Select(x =>
                        new ARCAFacturaItem
                        {
                            Descripcion =
                                x.Descripcion,

                            Cantidad =
                                x.Cantidad,

                            PrecioUnitario =
                                x.Precio
                        })
                    .ToList();

            var total =
                arcaItems.Sum(
                    x => x.Cantidad *
                         x.PrecioUnitario);

            var iva =
                Math.Round(total * 21m / 121m, 2);

            var neto = total - iva;

            var arcaRequest =
                new ARCAFacturaRequest
                {
                    PuntoVenta = ARCAConstants.PuntoVenta,

                    TipoComprobante = ARCAConstants.FacturaB,

                    NumeroComprobante =
                        siguienteComprobante,

                    FechaComprobante =
                        DateTime.Today,

                    DocTipo =
                        request.TipoDocumento == "DNI"
                            ? 96
                            : 80,

                    DocNro =
                        long.Parse(
                            request.NumeroDocumento),

                    ImpTotal = total,
                    ImpNeto = neto,

                    Items = arcaItems
                };

            var resultado = await _arca.EmitirFactura(
                arcaRequest);

            resultado.Total = total;
            resultado.Iva = iva;

            return resultado;
        }
    }
}
