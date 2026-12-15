using FacturasAutomaticas.DTOs;
using FacturasAutomaticas.Models;
using FacturasAutomaticas.Services.Interfaces;
using MTXCAHomo;
using WSFEV1Homo;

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

            dynamic client =
                CertificadoStore.EsProduccion
                    ? new WSFEV1Prod.ServiceSoapClient(WSFEV1Prod.ServiceSoapClient.EndpointConfiguration.ServiceSoap)
                    : new WSFEV1Homo.ServiceSoapClient(WSFEV1Homo.ServiceSoapClient.EndpointConfiguration.ServiceSoap);

            dynamic authRequest =
    CertificadoStore.EsProduccion
        ? new WSFEV1Prod.FEAuthRequest()
        : new WSFEV1Homo.FEAuthRequest();

            authRequest.Token =
                auth.Token;

            authRequest.Sign =
                auth.Sign;

            authRequest.Cuit =
                long.Parse(
                    _config["Arca:CUITRep"]!);

            dynamic detalle =
                CertificadoStore.EsProduccion
                    ? new WSFEV1Prod.FECAEDetRequest()
                    : new WSFEV1Homo.FECAEDetRequest();

            detalle.Concepto = 1;

            detalle.DocTipo = 99;
            detalle.DocNro = 0;

            detalle.CbteDesde =
                request.NumeroComprobante;

            detalle.CbteHasta =
                request.NumeroComprobante;

            detalle.CbteFch =
                DateTime.Now.ToString(
                    "yyyyMMdd");

            detalle.ImpTotal =
                (double)request.ImpTotal;

            detalle.ImpTotConc = 0;

            detalle.ImpNeto =
                (double)request.ImpNeto;

            detalle.ImpOpEx = 0;

            detalle.ImpTrib = 0;

            detalle.ImpIVA =
                (double)request.ImpIva;

            detalle.MonId = "PES";

            detalle.MonCotiz = 1;

            detalle.CondicionIVAReceptorId = 5;

            if (CertificadoStore.EsProduccion)
            {
                detalle.Iva =
                    new WSFEV1Prod.AlicIva[]
                    {
            new WSFEV1Prod.AlicIva
            {
                Id = 5,
                BaseImp =
                    (double)request.ImpNeto,
                Importe =
                    (double)request.ImpIva
            }
                    };
            }
            else
            {
                detalle.Iva =
                    new WSFEV1Homo.AlicIva[]
                    {
            new WSFEV1Homo.AlicIva
            {
                Id = 5,
                BaseImp =
                    (double)request.ImpNeto,
                Importe =
                    (double)request.ImpIva
            }
                    };
            }

            dynamic caeRequest =
                CertificadoStore.EsProduccion
                    ? new WSFEV1Prod.FECAERequest()
                    : new WSFEV1Homo.FECAERequest();

            dynamic cabecera =
                CertificadoStore.EsProduccion
                    ? new WSFEV1Prod.FECAECabRequest()
                    : new WSFEV1Homo.FECAECabRequest();

            cabecera.CantReg = 1;

            cabecera.PtoVta =
                ARCAConstants.PuntoVenta;

            cabecera.CbteTipo =
                ARCAConstants.FacturaB;

            caeRequest.FeCabReq =
                cabecera;

            if (CertificadoStore.EsProduccion)
            {
                caeRequest.FeDetReq =
                    new WSFEV1Prod.FECAEDetRequest[]
                    {
            detalle
                    };
            }
            else
            {
                caeRequest.FeDetReq =
                    new WSFEV1Homo.FECAEDetRequest[]
                    {
            detalle
                    };
            }

            var response =
                await client.FECAESolicitarAsync(
                    authRequest, caeRequest);

            var x = new WSFEV1Homo.ServiceSoapClient(WSFEV1Homo.ServiceSoapClient.EndpointConfiguration.ServiceSoap);

            //FECAESolicitarResponse response2 = x.FECAESolicitarAsync(authRequest, caeRequest);

            ComprobanteEmitidaResponse emitida = new ComprobanteEmitidaResponse();

            var errors = response.Body.FECAESolicitarResult.Errors;

            if (errors != null)
            {
                foreach (var p in errors.GetType().GetProperties())
                {
                    Console.WriteLine($"{p.Name}: {p.GetValue(errors)}");
                }
            }
            if (response.Body
                    .FECAESolicitarResult
                    .FeDetResp != null
                &&
                response.Body
                    .FECAESolicitarResult
                    .FeDetResp.Length > 0)
            {
                var responseDetalle =
                    response.Body
                        .FECAESolicitarResult
                        .FeDetResp[0];

                emitida.Cae =
                    Convert.ToInt64( responseDetalle.CAE);

                emitida.NumeroComprobante =
                    (int)responseDetalle.CbteDesde;

                emitida.VencimientoCae =
                    new DateTime(Convert.ToInt32(responseDetalle.CAEFchVto.Substring(0, 4)), Convert.ToInt32(responseDetalle.CAEFchVto.Substring(4, 2)), 
                    Convert.ToInt32(responseDetalle.CAEFchVto.Substring(6)));
            }

            return emitida;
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

            dynamic authRequest =
                CertificadoStore.EsProduccion
                    ? new WSFEV1Prod.FEAuthRequest()
                    : new WSFEV1Homo.FEAuthRequest();

            var x = new WSFEV1Homo.ServiceSoapClient(
                        WSFEV1Homo.ServiceSoapClient.EndpointConfiguration.ServiceSoap);

            authRequest.Token =
                credenciales.Token;

            authRequest.Sign =
                credenciales.Sign;

            authRequest.Cuit =
                long.Parse(
                    _config["Arca:CUITRep"]!);

            dynamic result =
                await client
                    .FECompUltimoAutorizadoAsync(
                        authRequest, ARCAConstants.PuntoVenta, ARCAConstants.FacturaB);

            return ++result.Body.FECompUltimoAutorizadoResult.CbteNro;
        }
    }
}
