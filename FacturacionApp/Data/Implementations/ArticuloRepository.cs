using FacturacionApp.Data.Interfaces;
using FacturacionApp.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FacturacionApp.Data.Implementations
{
    public class ArticuloRepository : IArticuloRepository
    {
        private readonly FacturacionAppContext _context;

        public ArticuloRepository(FacturacionAppContext contexto)
        {
            _context = contexto;
        }
        public void Create(Articulo articulo)
        {
            _context.Articulos.Add(articulo);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var ArticuloEliminar = GetArticulo(id);
            if (ArticuloEliminar != null)
            {
                _context.Remove(ArticuloEliminar);
                _context.SaveChanges();
            }
        }

        public List<Articulo> GetAll()
        {
            return _context.Articulos.ToList();
        }

        public Articulo? GetArticulo(int id)
        {
            return _context.Articulos.Find(id);
        }

        public void Update(Articulo articulo)
        {
            _context.Update(articulo);
            _context.SaveChanges();
        }
    }
}
