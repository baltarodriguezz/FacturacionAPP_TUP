using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FacturacionApp.Data.Utils
{
    public class ParameterSQL
    {
            public string Nombre { get; set; }               
            public object? Valor { get; set; }               
            public SqlDbType TipoDato { get; set; }          
            public ParameterDirection Direction { get; set; } // Input / Outpu

        // Para parámetros de entrada
        public ParameterSQL(string nombre, object valor)
        {
            Nombre = nombre;
            Valor = valor;
            TipoDato = SqlDbType.VarChar; 
            Direction = ParameterDirection.Input;
        }

        // Para parámetros de salida
        public ParameterSQL(string nombre, SqlDbType tipoDato, ParameterDirection direction)
        {
            Nombre = nombre;
            TipoDato = tipoDato;
            Direction = direction;
        }

    }
}
