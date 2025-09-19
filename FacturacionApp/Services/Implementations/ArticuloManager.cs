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
    public class ArticuloManager : IArticuloManager
    {
        private IArticuloRepository _articuloRepository;

        public ArticuloManager(IArticuloRepository repo)
        {
            _articuloRepository = repo;
        }

        public Task<bool> BorrarArticulo(int Nro)
        {
            throw new NotImplementedException();
        }

        public Task<bool> CrearArticulo(Articulo a)
        {
            throw new NotImplementedException();
        }

        public Task<bool> MOdificarArticulo(Articulo a)
        {
            throw new NotImplementedException();
        }

        public Task<Articulo?> ObtenerArticulo(int Nro)
        {
            throw new NotImplementedException();
        }

        public Task<List<Articulo>> ObtenerTodosArticulos()
        {
            throw new NotImplementedException();
        }
    }
}
