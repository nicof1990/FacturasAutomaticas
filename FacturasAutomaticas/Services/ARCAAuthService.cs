using FacturasAutomaticas.DTOs;
using FacturasAutomaticas.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using System.Net.Sockets;
using System.Security.Cryptography.Pkcs;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Text.Json;
using System.Xml.Linq;

namespace FacturasAutomaticas.Services
{
    public class ARCAAuthService: Interfaces.IARCAAuthService
    {
        private readonly IConfiguration _config;

        public ARCAAuthService(
            IConfiguration config)
        {
            _config = config;
        }
        public X509Certificate2 CargarCertificado()
        {
            var password =
                Environment.GetEnvironmentVariable(
                    "ARCA_PFX_PASSWORD");

            if (CertificadoStore.PfxBytes == null)
            {
                throw new Exception(
                    "No hay certificado cargado.");
            }

            var certificado =
                new X509Certificate2(
                    CertificadoStore.PfxBytes,
                    password,
                    X509KeyStorageFlags.Exportable);

            return certificado;
        }

        private string CrearSoapLoginCms(
    string cmsBase64)
        {
            return $"""
<?xml version="1.0" encoding="utf-8"?>
<soap:Envelope
 xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance"
 xmlns:xsd="http://www.w3.org/2001/XMLSchema"
 xmlns:soap="http://schemas.xmlsoap.org/soap/envelope/">
  <soap:Body>
    <loginCms
      xmlns="http://wsaa.view.sua.dvadac.desein.afip.gov">
      <in0>{cmsBase64}</in0>
    </loginCms>
  </soap:Body>
</soap:Envelope>
""";
        }

        public async Task<LoginTicketResponse> ObtenerTokenYSign()
        {
            LoginTicketResponse responseTicket = new LoginTicketResponse();

            if (File.Exists(
    "loginTicket.json"))
            {
                var json =
                    File.ReadAllText(
                        "loginTicket.json");

                var ticket =
                    JsonSerializer.Deserialize<
                        LoginTicketResponse>(
                        json);

                Console.WriteLine(ticket.Token);
                Console.WriteLine(ticket.Sign);

                if (ticket != null)
                {
                    responseTicket = ticket;
                }
            }
            else
            {

                var traXml =
        GenerarTraXml();

                var cms =
                    FirmarTra(traXml);

                var soap =
                    CrearSoapLoginCms(cms);

                var httpClient =
        new HttpClient();

                httpClient.DefaultRequestHeaders.Add(
        "SOAPAction",
        "loginCms");

                var content =
        new StringContent(
            soap,
            Encoding.UTF8,
            "text/xml");

                string url = "";

                if (CertificadoStore.EsProduccion)
                {
                    url = _config["Arca:WsaaUrlProd"];
                }
                else
                {                    
                    url = _config["Arca:WsaaUrl"];
                }

                var response =
        await httpClient.PostAsync(
            url,
            content);

                var responseXml =
        await response.Content
            .ReadAsStringAsync();

                // por ahora
                Console.WriteLine(
                    responseXml);

                var document =
                    XDocument.Parse(responseXml);

                var loginCmsReturn =
                    document
                        .Descendants()
                        .First(x =>
                            x.Name.LocalName ==
                            "loginCmsReturn")
                        .Value;

                var ticketDocument =
                    XDocument.Parse(
                        loginCmsReturn);

                var token =
                    ticketDocument
                        .Descendants()
                        .First(x => x.Name.LocalName == "token")
                        .Value;

                var sign =
                    ticketDocument
                        .Descendants()
                        .First(x => x.Name.LocalName == "sign")
                        .Value;

                responseTicket.Sign = sign;
                responseTicket.Token = token;

                var json =
        JsonSerializer.Serialize(responseTicket);

                File.WriteAllText(
                    "loginTicket.json",
                    json);  
            }

            return responseTicket;
        }

        public LoginTicketRequest
    CrearLoginTicketRequest()
        {
            return new LoginTicketRequest
            {
                UniqueId =
                    DateTimeOffset
                        .UtcNow
                        .ToUnixTimeSeconds()
                        .ToString(),

                GenerationTime =
                    DateTime.UtcNow.AddMinutes(-10),

                ExpirationTime =
                    DateTime.UtcNow.AddMinutes(10),

                Service =
                    "wsmtxca"
            };
        }

        public string GenerarTraXml()
        {
            long uniqueId =
                  DateTimeOffset.UtcNow
                      .ToUnixTimeSeconds();

            string generationTime =
                DateTime.UtcNow
                    .AddMinutes(-10).AddHours(-3)
                    .ToString("yyyy-MM-ddTHH:mm:ss");

            string expirationTime =
                DateTime.UtcNow
                    .AddMinutes(10)
                    .ToString("yyyy-MM-ddTHH:mm:ss");

            return $"""
<?xml version="1.0" encoding="UTF-8"?>
<loginTicketRequest version="1.0">
  <header>
    <uniqueId>{uniqueId}</uniqueId>
    <generationTime>{generationTime}</generationTime>
    <expirationTime>{expirationTime}</expirationTime>
  </header>
  <service>wsmtxca</service>
</loginTicketRequest>
""";
        }

        public string FirmarTra(
    string traXml)
        {
            var certificado =
                CargarCertificado();

            var contentInfo =
                new ContentInfo(
                    Encoding.UTF8.GetBytes(
                        traXml));

            var signedCms =
                new SignedCms(
                    contentInfo);

            var cmsSigner =
                new CmsSigner(
                    SubjectIdentifierType.IssuerAndSerialNumber,
                    certificado);

            signedCms.ComputeSignature(
                cmsSigner);

            return Convert.ToBase64String(
                signedCms.Encode());
        }

        public string GenerarCms()
        {
            var xml =
                GenerarTraXml();

            return FirmarTra(xml);
        }
    }
}
