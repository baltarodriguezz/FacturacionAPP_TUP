using FacturacionApp.Data.Implementations;
using FacturacionApp.Data.Interfaces;
using FacturacionApp.Models;
using FacturacionApp.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace WebApi_Facturacion.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FacturasController : ControllerBase
    {
        private readonly IFacturaManager _facturaManager;

        public FacturasController(IFacturaManager repo)
        {
            _facturaManager = repo;
        }

        [HttpGet("{nro}")]
        public async Task<IActionResult> Get(int nro)
        {
            try
            {
                var factura = await _facturaManager.ObtenerFactura(nro);
                if (factura != null)
                {
                    return Ok(factura);
                }
                else
                {
                    return NotFound("No se encontro la factura");
                }
            }
            catch (Exception)
            {
                return StatusCode(500, "Ha ocurrido un error");
            }
        }

        [HttpGet]

        public async Task<IActionResult> Get()
        {
            try
            {
                var facturas = await _facturaManager.ObtenerTodasFacturas();
                if (facturas != null)
                {
                    return Ok(facturas);
                }
                else
                {
                    return NotFound("No se encontraron facturas");
                }

            }
            catch (Exception)
            {
                return StatusCode(500, "Ha ocurrido un error");
            }
        }

        [HttpPost]

        public async Task<IActionResult> Post([FromBody] Factura factura)
        {
            try
            {
                if (IsValid(factura))
                {
                    await _facturaManager.CrearFactura(factura);
                    return Ok("Factura creado correctamente");
                }
                else
                {
                    return BadRequest("Los datos no son correctos o incompletos");
                }
            }
            catch
            {
                return StatusCode(500, "Ha ocurrido un error");
            }
        }


        [HttpDelete("{nro}")]

        public async Task<IActionResult> Delete(int nro)
        {
            try
            {

                var factura = await _facturaManager.ObtenerFactura(nro);
                if (factura == null)
                {
                    return NotFound($"No se encontró la factura con número {nro}");
                }

                await _facturaManager.BorrarFactura(nro);

                return Ok($"Factura {nro} eliminada correctamente");
            }
            catch(Exception)
            {
                return StatusCode(500, "Ha ocurrido un error");
            }
        }

        [HttpPut]

        public async Task<IActionResult> Put([FromBody] Factura factura)
        {
            try
            {
                if (IsValid(factura))
                {
                    await _facturaManager.MOdificarFactura(factura);
                    return Ok("Factura modificada de manera correcta");
                }
                else
                {
                    return BadRequest("Los datos no son correctos o incompletos");
                }
            }
            catch
            {
                return StatusCode(500, "Ha ocurrido un error");
            }
        }
        private bool IsValid(Factura factura)
        {
            return !string.IsNullOrEmpty(factura.Cliente) && factura.IdFormaPago.HasValue && factura.IdFormaPago > 0 && factura.DetallesFacturas.All(d => d.Cantidad > 0 && d.PrecioDetalle > 0);
        }
    }
}

