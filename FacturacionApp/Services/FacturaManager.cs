using FacturacionApp.Data.Interfaces;
using FacturacionApp.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FacturacionApp.Services
{
    public class FacturaManager : IFacturaManager
    {
        IFacturaRepository _facturaManager;

        public FacturaManager(IFacturaRepository repo)
        {
            _facturaManager = repo;
        }

        public bool Create(Factura factura)
        {
            return _facturaManager.Create(factura);
        }

        public bool Delete(int Nro)
        {
            return _facturaManager.Delete(Nro);
        }

        public List<Factura> GetAll()
        {
            return _facturaManager.GetAll();
        }

        public Factura GetFactura(int Nro)
        {
            return _facturaManager.GetFactura(Nro);
        }

        public bool Update(Factura factura)
        {
            throw new NotImplementedException();
        }
    }
}
