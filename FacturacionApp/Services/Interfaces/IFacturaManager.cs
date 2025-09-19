using FacturacionApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FacturacionApp.Services.Interfaces
{
    public interface IFacturaManager
    {
        Task<List<Factura>> ObtenerTodasFacturas();

        Task<bool> BorrarFactura(int Nro);

        Task<Factura?> ObtenerFactura(int Nro);

        Task<bool> CrearFactura(Factura factura);

        Task<bool> MOdificarFactura(Factura factura);
    }
}
