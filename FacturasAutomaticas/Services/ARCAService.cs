using FacturasAutomaticas.DTOs;
using FacturasAutomaticas.Models;
using FacturasAutomaticas.Services.Interfaces;
using MTXCAHomo;

namespace FacturasAutomaticas.Services
{
    public class ARCAService : IARCAService
    {
        private readonly IARCAAuthService _auth;
        private readonly IConfiguration _config;

        public ARCAService(
            IARCAAuthService auth,
            IConfiguration configuration)
        {
            _auth = auth;
            _config = configuration;
        }

        public async Task<ComprobanteEmitidaResponse> EmitirFactura(ARCAFacturaRequest request)
        {
            var auth =
     await _auth
         .ObtenerTokenYSign();

            dynamic client2 = new MTXCAHomo.MTXCAServicePortTypeClient();

            dynamic client =
                CertificadoStore.EsProduccion
                    ? new WSFEV1Prod.ServiceSoapClient(WSFEV1Prod.ServiceSoapClient.EndpointConfiguration.ServiceSoap)
                    : new WSFEV1Homo.ServiceSoapClient(WSFEV1Homo.ServiceSoapClient.EndpointConfiguration.ServiceSoap);

            dynamic soapRequest =
                CertificadoStore.EsProduccion
                    ? new WSFEV1Prod.FECAESolicitarRequest()
                    : new WSFEV1Homo.FECAESolicitarRequest();

            dynamic requestBody =
                CertificadoStore.EsProduccion
                    ? new WSFEV1Prod.FECAESolicitarRequestBody()
                    : new WSFEV1Homo.FECAESolicitarRequestBody();

            dynamic authWSFEV = CertificadoStore.EsProduccion
                    ? new WSFEV1Prod.FEAuthRequest()
                    : new WSFEV1Homo.FEAuthRequest();

            requestBody.Auth = authWSFEV;

            requestBody.Auth.Token =
                auth.Token;

            requestBody.Auth.Sign =
                auth.Sign;

            requestBody.Auth.Cuit =
                long.Parse(
                    _config["Arca:CUITRep"]!);

            var fecha =
                DateTime.Now
                    .ToString("yyyyMMdd");

            dynamic cab =
                CertificadoStore.EsProduccion
                    ? new WSFEV1Prod.FECAECabRequest()
                    : new WSFEV1Homo.FECAECabRequest();

            cab.CantReg = 1;
            cab.PtoVta = ARCAConstants.PuntoVenta;
            cab.CbteTipo = request.TipoComprobante;

            dynamic det =
                CertificadoStore.EsProduccion
                    ? new WSFEV1Prod.FECAEDetRequest()
                    : new WSFEV1Homo.FECAEDetRequest();

            det.Concepto = 1;

            det.DocTipo =
                request.DocTipo;

            det.DocNro =
                request.DocNro;

            det.CbteDesde =
                request.NumeroComprobante;

            det.CbteHasta =
                request.NumeroComprobante;

            det.CbteFch =
                fecha;

            det.CondicionIVAReceptorId = 5;

            det.ImpTotal =
                request.ImpTotal;

            det.ImpTotConc = 0;

            det.ImpNeto =
                request.ImpNeto;

            det.ImpOpEx = 0;

            det.ImpTrib = 0;

            det.ImpIVA =
                request.ImpIva;

            det.MonId = "PES";

            det.MonCotiz = 1;

            dynamic alicuota =
                CertificadoStore.EsProduccion
                    ? new WSFEV1Prod.AlicIva()
                    : new WSFEV1Homo.AlicIva();

            alicuota.Id = 5;
            alicuota.BaseImp = request.ImpNeto;
            alicuota.Importe = request.ImpIva;

            det.Iva = new[] { alicuota };

            dynamic caeRequest =
                CertificadoStore.EsProduccion
                    ? new WSFEV1Prod.FECAERequest()
                    : new WSFEV1Homo.FECAERequest();

            caeRequest.FeCabReq = cab;
            caeRequest.FeDetReq = new[] { det }; ;

            requestBody.FeCAEReq =
                caeRequest;

            soapRequest.Body =
                requestBody;

            var response =
                await client
                    .FECAESolicitarAsync(
                        soapRequest);

            var errors = response.arrayErrores?.FirstOrDefault();

            if (errors != null)
            {
                foreach (var p in errors.GetType().GetProperties())
                {
                    Console.WriteLine($"{p.Name}: {p.GetValue(errors)}");
                }
            }

            response.Cae = response.comprobanteResponse.CAE;
            response.NumeroComprobante = response.comprobanteResponse.numeroComprobante;
            response.VencimientoCae = response.comprobanteResponse.fechaVencimientoCAE;

            return response;
        }

        public async Task<long> ObtenerUltimoComprobante(int puntoVenta, int tipoComprobante)
        {
            var credenciales =
     await _auth
         .ObtenerTokenYSign();

            dynamic client =
                CertificadoStore.EsProduccion
                    ? new WSFEV1Prod.ServiceSoapClient(
                        WSFEV1Prod.ServiceSoapClient.EndpointConfiguration.ServiceSoap)
                    : new WSFEV1Homo.ServiceSoapClient(
                        WSFEV1Homo.ServiceSoapClient.EndpointConfiguration.ServiceSoap);

            dynamic request =
                CertificadoStore.EsProduccion
                    ? new WSFEV1Prod.FECompUltimoAutorizadoRequest()
                    : new WSFEV1Homo.FECompUltimoAutorizadoRequest();

            dynamic body =
                CertificadoStore.EsProduccion
                    ? new WSFEV1Prod.FECompUltimoAutorizadoRequestBody()
                    : new WSFEV1Homo.FECompUltimoAutorizadoRequestBody();

            dynamic auth =
                CertificadoStore.EsProduccion
                    ? new WSFEV1Prod.FEAuthRequest()
                    : new WSFEV1Homo.FEAuthRequest();

            auth.Token =
                credenciales.Token;

            auth.Sign =
                credenciales.Sign;

            auth.Cuit =
                long.Parse(
                    _config["Arca:CUITRep"]!);

            body.Auth =
                auth;

            body.PtoVta =
                ARCAConstants.PuntoVenta;

            body.CbteTipo =
                ARCAConstants.FacturaB;

            request.Body =
                body;

            dynamic result =
                await client
                    .FECompUltimoAutorizadoAsync(
                        request);

            return ++result.numeroComprobante;
        }
    }
}
