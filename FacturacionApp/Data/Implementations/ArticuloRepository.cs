using FacturacionApp.Data.Interfaces;
using FacturacionApp.Data.Utils;
using FacturacionApp.Domain;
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
        public ArticuloRepository()
        {
            
        }
        public bool Create(Articulo articulo)
        {
            bool result = true;
            var paramFacturas = new List<ParameterSQL>()
            {   new ParameterSQL("@nombre",articulo.Nombre),
                new ParameterSQL("@pre_unitario", articulo.Precio_unitario)};
            var filas = DataHelper.GetInstance().ExecuteNoQuery("SP_INSERTAR_ARTICULO", paramFacturas);
            if (filas == 0)
                result = false;
            return result;
        }

        public bool Delete(int id)
        {
            bool result = true;
            var param = new List<ParameterSQL>()
            {
                new ParameterSQL("@id_articulo", id)
            };
            var filas = DataHelper.GetInstance().ExecuteNoQuery("SP_ELIMINAR_ARTICULO", param);
            if (filas == 0)
                result = false;
            return result;
        }

        public List<Articulo> GetAll()
        {
            List<Articulo> articulos = new List<Articulo>();
            var dt = DataHelper.GetInstance().ExecuteSPQuery("SP_RECUPERAR_ARTICULOS",null);
            foreach (DataRow row in dt.Rows)
            {
                Articulo a = new Articulo()
                {
                    Id = row["id"] != DBNull.Value ? Convert.ToInt32(row["id"]) : 0,
                    Nombre = row["nombre"] != DBNull.Value ? row["nombre"].ToString() : string.Empty,
                    Precio_unitario = row["pre_unitario"] != DBNull.Value ? Convert.ToDouble(row["pre_unitario"]) : 0,
                    Activo = row["activo"] != DBNull.Value ? Convert.ToBoolean(row["activo"]) : true
                };
                articulos.Add(a);
            }

            return articulos;
        }

        public Articulo GetArticulo(int id)
        {
            Articulo a = new Articulo();
            var paramFactura = new List<ParameterSQL>()
            {
                new ParameterSQL("@id_articulo", id)
            };
            var dt = DataHelper.GetInstance().ExecuteSPQuery("SP_RECUPERAR_ARTICULOS_POR_ID",paramFactura);
            foreach (DataRow row in dt.Rows)
            {
                a.Id = row["id"] != DBNull.Value ? Convert.ToInt32(row["id"]) : 0;
                a.Nombre = row["nombre"] != DBNull.Value ? row["nombre"].ToString() : string.Empty;
                a.Precio_unitario = row["pre_unitario"] != DBNull.Value ? Convert.ToDouble(row["pre_unitario"]) : 0;
                a.Activo = row["activo"] != DBNull.Value ? Convert.ToBoolean(row["activo"]) : true;
            };
            return a;
        }

        public bool Update(Articulo articulo)
        {
            bool result = true;
            var param = new List<ParameterSQL>()
            {
                new ParameterSQL("@nombre",articulo.Nombre),
                new ParameterSQL("@pre_unitario",articulo.Precio_unitario),
                new ParameterSQL("@id_articulo",articulo.Id)

            };
            var filas = DataHelper.GetInstance().ExecuteNoQuery("SP_ACTUALIZAR_ARTICULO", param);
            if(filas == 0)
                result = false;
            return result;
        }
    }
}
