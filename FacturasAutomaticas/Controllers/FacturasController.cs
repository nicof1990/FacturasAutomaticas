using FacturasAutomaticas.DTOs;
using FacturasAutomaticas.Services;
using FacturasAutomaticas.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FacturasAutomaticas.Controllers
{
    [ApiController]
    [Route("api/facturas")]
    public class FacturasController : ControllerBase
    {
        private readonly IInvoiceService _service;
        private readonly IARCAAuthService _auth;
        public FacturasController(
            IInvoiceService service,
            IARCAAuthService auth)
        {
            _service = service;
            _auth = auth;
        }

        [HttpPost]
        public async Task<IActionResult> Emitir(
            EmitirFacturaRequest request)
        {
            var cert =
            _auth.CargarCertificado();

                    Console.WriteLine(
                        cert.Subject);

                    Console.WriteLine(
                        cert.NotAfter);

            if (string.IsNullOrWhiteSpace(
                    request.Cliente))
            {
                return BadRequest(
                    "Cliente obligatorio");
            }

            if (request.Items.Count == 0)
            {
                return BadRequest(
                    "La factura no tiene items");
            }

            if (request.Items.Sum(x => x.Cantidad * x.Precio) <= 0)
            {
                return (IActionResult)Task.FromResult(
                    new ComprobanteEmitidaResponse
                    {
                        Exito = false,
                        Error = "El total debe ser mayor que cero"
                    });
            }

            if (request.Items.Count == 0)
            {
                return (IActionResult)Task.FromResult(
                    new ComprobanteEmitidaResponse
                    {
                        Exito = false,
                        Error = "La factura no tiene items"
                    });
            }

            var resultado =
                await _service.EmitirFactura(
                    request);

            if (resultado.Exito)
            {
                return BadRequest(
                    resultado);
            }

            return Ok(resultado);
        }
    }
}
