using FacturacionApp.Data.Utils;
using FacturacionApp.Domain;
using FacturacionApp.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace FacturacionApp.Fachadas
{
    public class FacturacionApi : IFacturacionApi
    {
        private IArticuloManager articuloManager;
        private IFacturaManager facturaManager;
        private readonly UnitOfWork _unitOfWork;
        public FacturacionApi()
        {
            _unitOfWork = new UnitOfWork();
        }


        public FacturacionApi(IArticuloManager a, IFacturaManager f)
        {
            articuloManager = a;
            facturaManager = f;
        }

        public bool Create(Factura factura)
        {
            bool result = _unitOfWork.FacturaRepository.Create(factura);

            if (!result)
            {
                _unitOfWork.Rollback();
                return false;
            }

            _unitOfWork.SaveChanges(); 
            return true;
        }

        public bool Update(Factura factura)
        {
            bool result = _unitOfWork.FacturaRepository.Update(factura);

            if (!result)
            {
                _unitOfWork.Rollback();
                return false;
            }

            _unitOfWork.SaveChanges(); 
            return true;
        }


        public List<Factura> GetAllFacturas()
        {
            return facturaManager.GetAll(); 
        }

        public Factura GetFactura(int nro)
        {
            return facturaManager.GetFactura(nro);
        }

        public List<Articulo> GetAllArticulos()
        {
            return articuloManager.GetAll();
        }

        public bool DeleteFac(int Nro)
        {
            return facturaManager.Delete(Nro);
        }

        public bool DeleteArt(int id)
        {
            return articuloManager.Delete(id);
        }

        public Articulo GetArticulo(int id)
        {
            return articuloManager.GetArticulo(id);
        }

        public bool Create(Articulo articulo)
        {
            return articuloManager.Create(articulo);
        }

        public bool Update(Articulo articulo)
        {
            return articuloManager.Update(articulo);
        }
    }

}
