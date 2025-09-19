using FacturacionApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FacturacionApp.Services.Interfaces
{
    public interface IArticuloManager
    {
        Task<List<Articulo>> ObtenerTodosArticulos();
        Task<bool> BorrarArticulo(int Nro);

        Task<Articulo?> ObtenerArticulo(int Nro);

        Task<bool> CrearArticulo(Articulo a);

        Task<bool> MOdificarArticulo(Articulo a);
    }
}
