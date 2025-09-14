using FacturacionApp.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FacturacionApp.Data.Interfaces
{
    public interface IArticuloRepository
    {
        List<Articulo> GetAll();

        bool Delete(int id); 

        Articulo GetArticulo(int id);

        bool Create(Articulo articulo);

        bool Update(Articulo articulo);

    }
}
