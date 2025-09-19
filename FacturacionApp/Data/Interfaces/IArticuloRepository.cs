using FacturacionApp.Models;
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

        void Delete(int id); 

        Articulo? GetArticulo(int id);

        void Create(Articulo articulo);

        void Update(Articulo articulo);

    }
}
