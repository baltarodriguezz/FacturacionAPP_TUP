using FacturacionApp.Data.Utils;
using FacturacionApp.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FacturacionApp.Fachadas
{
    public interface IFacturacionApi
    {

        List<Factura> GetAllFacturas();

        bool DeleteFac(int Nro);

        Factura GetFactura(int Nro);

        bool Create(Factura factura);

        bool Update(Factura factura);
        List<Articulo> GetAllArticulos();

        bool DeleteArt(int id);

        Articulo GetArticulo(int id);

        bool Create(Articulo articulo);

        bool Update(Articulo articulo);
    }
}
