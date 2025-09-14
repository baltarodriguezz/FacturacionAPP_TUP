using FacturacionApp.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FacturacionApp.Services
{
    public interface IFacturaManager
    {
        List<Factura> GetAll();

        bool Delete(int Nro);

        Factura GetFactura(int Nro);

        bool Create(Factura factura);

        bool Update(Factura factura);
    }
}
