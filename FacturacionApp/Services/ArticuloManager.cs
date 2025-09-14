using FacturacionApp.Data.Interfaces;
using FacturacionApp.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FacturacionApp.Services
{
    public class ArticuloManager : IArticuloManager
    {
        IArticuloRepository _repository;

        public ArticuloManager(IArticuloRepository repo)
        {
            _repository = repo;
        }

        public bool Create(Articulo articulo)
        {
            return _repository.Create(articulo);
        }

        public bool Delete(int id)
        {
            return _repository.Delete(id);
        }

        public List<Articulo> GetAll()
        {
            return _repository.GetAll();
        }

        public Articulo GetArticulo(int id)
        {
            return _repository.GetArticulo(id);
        }

        public bool Update(Articulo articulo)
        {
            return _repository.Update(articulo);
        }
    }
}
