using FacturacionApp.Data.Interfaces;
using FacturacionApp.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace FacturacionApp.Data.Implementations
{
    //El Repository solo maneja acceso a datos
    //Insert, delete, update, select ... se conecta con la base de datos(operaciones crud)
    public class FacturaRepository : IFacturaRepository
    {

        private readonly FacturacionAppContext _context;

        public FacturaRepository(FacturacionAppContext contexto)
        {
            _context = contexto;
        }
        public async Task<List<Factura>> GetAll()
        {
            return await _context.Facturas.Where(f => f.Activo == true).ToListAsync(); // traeme todas las facturas donde el ativo sea igual a true
        }

        public async Task<Factura?> GetFactura(int Nro)
        {
            return await _context.Facturas.FirstOrDefaultAsync(f => f.NroFactura == Nro && f.Activo == true); // traeme la factura donde le nro de factrura sea igual al numero por parametro y que sea act
        }

        public async Task<bool> Update(Factura factura)
        {
            var entity = await _context.Facturas
                .Include(f => f.DetallesFacturas)  // ademas te traiga los detalles de esa factura
                // sin el incluide , no traeria los detalles, solo la factura
                .FirstOrDefaultAsync(f => f.NroFactura == factura.NroFactura && f.Activo == true);

            if (entity == null)
                return false;

            entity.Cliente = factura.Cliente;
            entity.IdFormaPago = factura.IdFormaPago;

            // Elimino detalles viejos
            _context.DetallesFacturas.RemoveRange(entity.DetallesFacturas);

            // Asigno nuevos
            entity.DetallesFacturas = factura.DetallesFacturas;

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> Create(Factura factura)
        {
            _context.Facturas.Add(factura);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> Delete(int Nro)
        {
            var entity = await _context.Facturas.FirstOrDefaultAsync(f => f.NroFactura == Nro && f.Activo == true);
            if (entity == null)
                return false;

            entity.Activo = false;

            return await _context.SaveChangesAsync() > 0;
        }
    }
}
