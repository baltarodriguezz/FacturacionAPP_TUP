using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FacturacionApp.Domain
{
    public class Articulo
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public double Precio_unitario { get; set; }

        public bool Activo { get; set; }


        public Articulo()
        {
            Nombre = string.Empty;
            Precio_unitario = 0;
            Id = 0;
            Activo = true;
        }

        public override string ToString()
        {
            return $"Id: {Id}, Nombre: {Nombre}, Precio Unitario: {Precio_unitario}";
        }
    }
}
