using FacturasAutomaticas.Services;
using FacturasAutomaticas.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FacturasAutomaticas.Controllers
{
    [ApiController]
    [Route("api/[controller]") ]
    public class ARCAAuthController : Controller
    {
        private readonly IARCAAuthService _auth;

        public ARCAAuthController(
            IARCAAuthService authService)
        {
            _auth = authService;
        }  
        [HttpGet("certificado")]
        public IActionResult Certificado()
        {
            var cert =
                _auth
                    .CargarCertificado();

            return Ok(new
            {
                cert.Subject,
                cert.NotBefore,
                cert.NotAfter
            });
        }

        [HttpGet("tra")]
        public IActionResult Tra()
        {
            var xml =
                _auth.GenerarTraXml();

            return Content(
                xml,
                "application/xml");
        }

        [HttpGet("login")]
        public async Task<IActionResult>
    Login()
        {
            var resultado =
                await _auth
                    .ObtenerTokenYSign();

            return Ok(resultado);
        }

        [HttpPost("certificado")]
        public async Task<IActionResult>
    SubirCertificado(
        IFormFile archivo)
        {
            if (archivo == null ||
                archivo.Length == 0)
            {
                return BadRequest(
                    "Archivo inválido.");
            }

            var carpeta =
                Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "certificados");

            Directory.CreateDirectory(
                carpeta);

            var ruta =
                Path.Combine(
                    carpeta,
                    "certificado.pfx");

            using var stream =
                new FileStream(
                    ruta,
                    FileMode.Create);

            await archivo.CopyToAsync(
                stream);

            return Ok();
        }
    }
}
