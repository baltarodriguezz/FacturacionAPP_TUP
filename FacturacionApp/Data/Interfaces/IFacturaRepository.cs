using FacturacionApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FacturacionApp.Data.Interfaces
{
    public interface IFacturaRepository
    {
        Task<List<Factura>> GetAll();

        Task<bool> Delete(int Nro);

        Task<Factura?> GetFactura(int Nro);

        Task<bool> Create(Factura factura);

        Task<bool> Update(Factura factura);
    }
}
