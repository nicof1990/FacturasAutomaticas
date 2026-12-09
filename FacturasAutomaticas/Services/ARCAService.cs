using FacturasAutomaticas.DTOs;
using FacturasAutomaticas.Models;
using FacturasAutomaticas.Services.Interfaces;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using MTXCAServiceClient;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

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

            var proximoNumero =
                await ObtenerUltimoComprobante(
                    ARCAConstants.PuntoVenta,
                    ARCAConstants.FacturaB);

            var subtotal =
                request.Items.Sum(i =>
        i.Cantidad * i.PrecioUnitario);

            var iva =
                Math.Round(
                    subtotal * 0.21m,
                    2);

            dynamic client = CertificadoStore.EsProduccion ?
                new WsmtxcaProd.MTXCAServicePortTypeClient() :
                new MTXCAServiceClient.MTXCAServicePortTypeClient();

                client.Endpoint.Binding.SendTimeout = TimeSpan.FromMinutes(5);
                client.Endpoint.Binding.ReceiveTimeout = TimeSpan.FromMinutes(5);
                client.Endpoint.Binding.OpenTimeout = TimeSpan.FromMinutes(5);
                client.Endpoint.Binding.CloseTimeout = TimeSpan.FromMinutes(5);

            dynamic item = CertificadoStore.EsProduccion ?
                new WsmtxcaProd.ItemType() :
                new MTXCAServiceClient.ItemType();

            if (!CertificadoStore.EsProduccion)
            {
                item =
                request.Items
            .Select(i => new ItemType
            {
                descripcion = i.Descripcion,

                cantidad = i.Cantidad,
                cantidadSpecified = true,

                precioUnitario = i.PrecioUnitario,
                precioUnitarioSpecified = true,

                codigoUnidadMedida = 7,

                codigoCondicionIVA = 5,

                unidadesMtx = 1,
                unidadesMtxSpecified = true,

                codigoMtx = "1",

                importeItem =
                    i.Cantidad * i.PrecioUnitario,
            })
            .ToArray();
            } 
            else
            {
                item =
                request.Items
            .Select(i => new WsmtxcaProd.ItemType
            {
                descripcion = i.Descripcion,

                cantidad = i.Cantidad,
                cantidadSpecified = true,

                precioUnitario = i.PrecioUnitario,
                precioUnitarioSpecified = true,

                codigoUnidadMedida = 7,

                codigoCondicionIVA = 5,

                unidadesMtx = 1,
                unidadesMtxSpecified = true,

                codigoMtx = "1",

                importeItem =
                    i.Cantidad * i.PrecioUnitario,
            })
            .ToArray();
            }

            var importeGravado =
    Math.Round(
        request.Items.Sum(i =>
            i.Cantidad * i.PrecioUnitario) / 1.21m,
        2);

            var importeIva =
                Math.Round(
                    request.Items.Sum(i =>
                        i.Cantidad * i.PrecioUnitario) - importeGravado,
                    2);

            dynamic soapRequest = CertificadoStore.EsProduccion ?
                new WsmtxcaProd.autorizarComprobanteRequest() :
                new MTXCAServiceClient.autorizarComprobanteRequest();

            if (!CertificadoStore.EsProduccion)
            {
                soapRequest =
                    new MTXCAServiceClient.autorizarComprobanteRequest
                    {
                        authRequest = new MTXCAServiceClient.AuthRequestType
                        {
                            token = auth.Token,
                            sign = auth.Sign,
                            cuitRepresentada = _config["Arca:CUITRep"] == null ? 0 : long.Parse(_config["Arca:CUITRep"])
                        },

                        comprobanteCAERequest =
                            new ComprobanteType
                            {
                                numeroPuntoVenta =
                                    ARCAConstants.PuntoVenta,

                                codigoTipoComprobante =
                                    (short)ARCAConstants.FacturaB,

                                numeroComprobante =
                                    proximoNumero,

                                codigoMoneda =
                                    "PES",

                                codigoConcepto = 1,

                                importeSubtotal =
                                    importeGravado,

                                importeTotal =
                                    request.ImpTotal,

                                arrayItems =
                                item,

                                condicionIVAReceptorSpecified
                                    = true,
                                condicionIVAReceptor =
                                    5,

                                cotizacionMoneda =
                                    1,
                                cotizacionMonedaSpecified =
                                    true,

                                importeGravado =
                                    importeGravado,

                                importeGravadoSpecified = true,

                                arraySubtotalesIVA = [
                                    new SubtotalIVAType
                                {
                                    codigo = 5,
                                    importe = importeIva
                                }
                                    ]
                            }
                    };
            } else
            {
                soapRequest =
                    new WsmtxcaProd.autorizarComprobanteRequest
                    {
                        authRequest = new WsmtxcaProd.AuthRequestType
                        {
                            token = auth.Token,
                            sign = auth.Sign,
                            cuitRepresentada = _config["Arca:CUITRep"] == null ? 0 : long.Parse(_config["Arca:CUITRep"])
                        },

                        comprobanteCAERequest =
                            new WsmtxcaProd.ComprobanteType
                            {
                                numeroPuntoVenta =
                                    ARCAConstants.PuntoVenta,

                                codigoTipoComprobante =
                                    (short)ARCAConstants.FacturaB,

                                numeroComprobante =
                                    proximoNumero,

                                codigoMoneda =
                                    "PES",

                                codigoConcepto = 1,

                                importeSubtotal =
                                    importeGravado,

                                importeTotal =
                                    request.ImpTotal,

                                arrayItems =
                                item,

                                condicionIVAReceptorSpecified
                                    = true,
                                condicionIVAReceptor =
                                    5,

                                cotizacionMoneda =
                                    1,
                                cotizacionMonedaSpecified =
                                    true,

                                importeGravado =
                                    importeGravado,

                                importeGravadoSpecified = true,

                                arraySubtotalesIVA = [
                                    new WsmtxcaProd.SubtotalIVAType
                                {
                                    codigo = 5,
                                    importe = importeIva
                                }
                                    ]
                            }
                    };
            }

            Console.WriteLine(soapRequest);
            
            var comprobanteAutorizado = await client.autorizarComprobanteAsync(soapRequest);

            Console.WriteLine(comprobanteAutorizado);

            var response = new ComprobanteEmitidaResponse();

            var errors = comprobanteAutorizado.arrayErrores?.FirstOrDefault();

            if (errors != null)
            {
                foreach (var p in errors.GetType().GetProperties())
                {
                    Console.WriteLine($"{p.Name}: {p.GetValue(errors)}");
                }
            }

            response.Cae = comprobanteAutorizado.comprobanteResponse.CAE;
            response.NumeroComprobante = comprobanteAutorizado.comprobanteResponse.numeroComprobante;
            response.VencimientoCae = comprobanteAutorizado.comprobanteResponse.fechaVencimientoCAE;

            return response;
        }

        public async Task<long> ObtenerUltimoComprobante(int puntoVenta, int tipoComprobante)
        {
            var credenciales =
                await _auth
                    .ObtenerTokenYSign();

            dynamic client =
                CertificadoStore.EsProduccion
                    ? new WsmtxcaProd.MTXCAServicePortTypeClient()
                    : new MTXCAServiceClient.MTXCAServicePortTypeClient();

            dynamic request =
    CertificadoStore.EsProduccion
        ? new WsmtxcaProd.MTXCAServicePortTypeClient()
        : new MTXCAServiceClient.MTXCAServicePortTypeClient();

            if (CertificadoStore.EsProduccion)
            {
                request =
                new WsmtxcaProd.consultarUltimoComprobanteAutorizadoRequest
                {
                    authRequest = new WsmtxcaProd.AuthRequestType
                    {
                        token = credenciales.Token,
                        sign = credenciales.Sign,
                        cuitRepresentada = _config["Arca:CUITRep"] == null ? 0 : long.Parse(_config["Arca:CUITRep"])
                    },

                    consultaUltimoComprobanteAutorizadoRequest =
                        new WsmtxcaProd.ConsultaUltimoComprobanteAutorizadoRequestType
                        {
                            codigoTipoComprobante = ARCAConstants.FacturaB,
                            numeroPuntoVenta = ARCAConstants.PuntoVenta
                        }
                };
            }
            else
            {
                request =
                new consultarUltimoComprobanteAutorizadoRequest
                {
                    authRequest = new AuthRequestType
                    {
                        token = credenciales.Token,
                        sign = credenciales.Sign,
                        cuitRepresentada = _config["Arca:CUITRep"] == null ? 0 : long.Parse(_config["Arca:CUITRep"])
                    },

                    consultaUltimoComprobanteAutorizadoRequest =
                        new ConsultaUltimoComprobanteAutorizadoRequestType
                        {
                            codigoTipoComprobante = ARCAConstants.FacturaB,
                            numeroPuntoVenta = ARCAConstants.PuntoVenta
                        }
                };
            }

            var result = await client.consultarUltimoComprobanteAutorizadoAsync(request);

            return ++result.numeroComprobante;
        }
    }
}
