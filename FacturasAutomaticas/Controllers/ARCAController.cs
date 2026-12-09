using FacturasAutomaticas.Services;
using FacturasAutomaticas.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FacturasAutomaticas.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ARCAController : Controller
    {
        private readonly IARCAService _arca;

        public ARCAController(
            IARCAService arcaService)
        {
            _arca = arcaService;
        }
        [HttpGet("ultimo")]
        public async Task<IActionResult>
            Ultimo()
        {
            var ultimo =
                await _arca
                    .ObtenerUltimoComprobante(
                        ARCAConstants.PuntoVenta,
                        ARCAConstants.FacturaB);

            return Ok(ultimo);
        }
    }
}
