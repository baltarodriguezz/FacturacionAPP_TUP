using FacturacionApp.Data.Implementations;
using FacturacionApp.Data.Utils;
using FacturacionApp.Domain;
using FacturacionApp.Fachadas;
using FacturacionApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi_Facturacion.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FacturasController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetFacturas()
        {
            var api = new FacturacionApi(new ArticuloManager(new ArticuloRepository()),
                                         new FacturaManager(new FacturaRepository()));

            var lst = api.GetAllFacturas();
            return Ok(lst);
        }


        [HttpPost]
        public IActionResult PostFactura([FromBody] Factura factura)
        {
            var api = new FacturacionApi(); 

            if (api.Create(factura))
                return Ok("Factura creada");

            return StatusCode(500, "Error al crear factura");
        }

        [HttpGet("{nro}")]
        public IActionResult GetFactura(int nro)
        {
            var api = new FacturacionApi(new ArticuloManager(new ArticuloRepository()),
                                         new FacturaManager(new FacturaRepository()));

            var lst = api.GetFactura(nro);
            return Ok(lst);
        }

        [HttpPut]
        public IActionResult UpdateFactura(Factura factura)
        {
            var api = new FacturacionApi(); // acá sí usa UnitOfWork

            if (api.Update(factura))
            {
                return Ok("Factura updateada");
            }
            else
            {
                return StatusCode(500, "Error al crear factura");
            }
        }

        [HttpDelete("{nro}")]

        public IActionResult DeleteFactura(int nro)
        {
            var api = new FacturacionApi(new ArticuloManager(new ArticuloRepository()),
                                         new FacturaManager(new FacturaRepository()));


            if (api.DeleteFac(nro))
            {
                return Ok("factura eliminada");
            }
            else
            {
                return StatusCode(500, "Error al eliminar la factura");
            }
        }
    }
}

