using FacturacionApp.Data.Interfaces;
using FacturacionApp.Models;
using FacturacionApp.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FacturacionApp.Services.Implementations
{

    //ACA SE AMPLIACA TODA LA LOGICA DE NEGOCIO
    //define las reglas de cómo debe funcionar tu aplicación, más allá de simplemente guardar o traer datos.
    public class FacturaManager : IFacturaManager
    {
        private IFacturaRepository _facturaRepository;

        public FacturaManager(IFacturaRepository repo)
        {
            _facturaRepository = repo;
        }

        public async Task<bool> BorrarFactura(int Nro)
        {
            return await _facturaRepository.Delete(Nro);
        }

        public async Task<bool> CrearFactura(Factura factura)
        {
            return await _facturaRepository.Create(factura);
        }

        public async Task<bool> MOdificarFactura(Factura factura)
        {
            return await _facturaRepository.Update(factura);
        }

        public async Task<Factura?> ObtenerFactura(int Nro)
        {
            return await _facturaRepository.GetFactura(Nro);
        }

        public async Task<List<Factura>> ObtenerTodasFacturas()
        {
            return await _facturaRepository.GetAll();
        }
    }
}
