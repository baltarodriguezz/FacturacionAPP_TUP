using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FacturacionApp.Domain
{
    public class DetalleFactura
    {
        public int idDetalle { get; set; }
        public int? Factura { get; set; }  // nullable, ya no es obligatorio
        public Articulo Articulo { get; set; }
        public int Cantidad { get; set; }

        public double Precio { get; set; }

        public double SubTotal()
        {
            return Cantidad * Precio;
        }
        public DetalleFactura()
        {
            Articulo = new Articulo();
            Cantidad = 0;
            idDetalle = 0;
            Factura = 0;
        }

        public override string ToString()
        {
            return $"Id Detalle: {idDetalle}, Articulo: {Articulo.Nombre}, Precio: {Precio}, Cantidad: {Cantidad}, SubTotal: {SubTotal():C}";
        }
    }
}
