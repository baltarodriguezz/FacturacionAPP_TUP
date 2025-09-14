using FacturacionApp.Data.Implementations;
using FacturacionApp.Domain;
using FacturacionApp.Fachadas;
using FacturacionApp.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi_Facturacion.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ArticulosController : ControllerBase
    {
        private readonly IArticuloManager _articuloManager;

        public ArticulosController(IArticuloManager articuloManager)
        {
            _articuloManager = articuloManager;
        }

        [HttpGet]
        public IActionResult GetArticulos()
        {

            var lst = _articuloManager.GetAll();
            return Ok(lst);
        }

        [HttpPost]
        public IActionResult PostArticulo([FromBody] Articulo articulo)
        {

            bool res = _articuloManager.Create(articulo);
            if (res)
            {
                return Ok("creada con exito");
            }
            else
            {
                return StatusCode(500, "Error al inseratr acrituclo");
            }
        }

        [HttpGet("{id}")]
        public IActionResult GetArticulo(int id)
        {

            var lst = _articuloManager.GetArticulo(id);
            return Ok(lst);
        }

        [HttpPut]
        public IActionResult UpdateArticulo(Articulo articulo)
        {
           

            if (_articuloManager.Update(articulo))
            {
                return Ok("Articulo updateada");
            }
            else
            {
                return StatusCode(500, "Error al updatear articulo");
            }
        }

        [HttpDelete("{id}")]

        public IActionResult DeleteArticulo(int id)
        {
            var api = new FacturacionApi(new ArticuloManager(new ArticuloRepository()),
                                         new FacturaManager(new FacturaRepository()));


            if (api.DeleteArt(id))
            {
                return Ok("Artiuclo eliminado");
            }
            else
            {
                return StatusCode(500, "Error al eliminar el articulo");
            }
        }
    }
}
