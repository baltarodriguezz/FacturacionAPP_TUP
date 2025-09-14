using FacturacionApp.Data.Interfaces;
using FacturacionApp.Data.Utils;
using FacturacionApp.Domain;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace FacturacionApp.Data.Implementations
{
    public class FacturaRepository : IFacturaRepository
    {
        private SqlConnection _connection;
        private SqlTransaction _transaction;

        public FacturaRepository()
        {
        }

        public FacturaRepository(SqlConnection connection, SqlTransaction transaction)
        {
            this._connection = connection;
            this._transaction = transaction;
        }
        public bool Create(Factura factura)
        {
            if (factura.Detalles == null || !factura.Detalles.Any())
            {
                // No se permite crear facturas sin detalles
                return false;
            }
            var param = new List<ParameterSQL>()
            {
                new ParameterSQL("@cliente", factura.Cliente),
                new ParameterSQL("@id_forma_pago" , factura.FormaPago.Id),
                new ParameterSQL("@nro_factura", SqlDbType.Int, ParameterDirection.Output)
            };
            int filas = DataHelper.GetInstance().ExecuteNoQueryTransaction("SP_INSERTAR_FACTURA", param, _transaction, _connection);
            if (filas == 0) 
                return false;

            int nrofactura = Convert.ToInt32(param.First(p => p.Nombre == "@nro_factura").Valor);
            
            foreach (var detail in factura.Detalles)
            {
                var paramD = new List<ParameterSQL>()
                 {
                     new ParameterSQL("@id_detalle",detail.idDetalle),
                     new ParameterSQL("@nro_factura",nrofactura),
                     new ParameterSQL("@id_articulo",detail.Articulo.Id),
                     new ParameterSQL("@cantidad",detail.Cantidad),
                     new ParameterSQL("@precio_detalle",detail.Precio)
                 };
                 int filas2 = DataHelper.GetInstance().ExecuteNoQueryTransaction("SP_INSERTAR_DETALLE", paramD, _transaction, _connection);
                if (filas2 == 0)
                    return false;

            }

            return true;
        }

        public bool Delete(int Nro)
        {
            bool result = true;
            var param = new List<ParameterSQL>()
            {
                new ParameterSQL("@nro_factura",Nro)
            };
            int filas = DataHelper.GetInstance().ExecuteNoQuery("SP_ELIMINAR_FACTURA", param);
            if (filas == 0) 
                result = false;

            return result;
        }

        public List<Factura> GetAll()
        {
            var facturas = new List<Factura>();
            var dtFacturas = DataHelper.GetInstance().ExecuteSPQuery("SP_RECUPERAR_FACTURAS", null);

            foreach (DataRow row in dtFacturas.Rows)
            {
                var f = new Factura
                {
                    Nro = Convert.ToInt32(row["nro_factura"]),
                    Fecha = Convert.ToDateTime(row["fecha"]),
                    Cliente = row["cliente"].ToString(),
                    FormaPago = new FormaPago
                    {
                        Id = Convert.ToInt32(row["id_forma_pago"])
                    },
                    Detalles = new List<DetalleFactura>()
                };

                // traer detalles de esta factura
                var param = new List<ParameterSQL>()
        {
            new ParameterSQL("@nro_factura", f.Nro)
        };

                var dtDetalles = DataHelper.GetInstance().ExecuteSPQuery("SP_RECUPERAR_DETALLES", param);

                foreach (DataRow drow in dtDetalles.Rows)
                {
                    var detalle = new DetalleFactura
                    {
                        idDetalle = Convert.ToInt32(drow["id_detalle"]),
                        Cantidad = Convert.ToInt32(drow["cantidad"]),
                        Precio = Convert.ToDouble(drow["precio_detalle"]),
                        Articulo = new Articulo
                        {
                            Id = Convert.ToInt32(drow["id_articulo"]),
                            Nombre = drow.Table.Columns.Contains("nombre_articulo") ? drow["nombre_articulo"].ToString() : string.Empty
                        }
                    };
                    f.Detalles.Add(detalle);
                }

                facturas.Add(f);
            }

            return facturas;
        }


        public Factura GetFactura(int nro)
        {
            Factura factura = null;

            var param = new List<ParameterSQL>()
    {
        new ParameterSQL("@nro_factura", nro)
    };

            // 1) Traer la factura
            var dt = DataHelper.GetInstance().ExecuteSPQuery("SP_RECUPERAR_FACTURA_POR_NRO", param);

            foreach (DataRow row in dt.Rows)
            {
                factura = new Factura
                {
                    Nro = row["nro_factura"] != DBNull.Value ? Convert.ToInt32(row["nro_factura"]) : 0,
                    Fecha = row["fecha"] != DBNull.Value ? Convert.ToDateTime(row["fecha"]) : DateTime.MinValue,
                    Cliente = row["cliente"] != DBNull.Value ? row["cliente"].ToString() : string.Empty,
                    FormaPago = new FormaPago
                    {
                        Id = row["id_forma_pago"] != DBNull.Value ? Convert.ToInt32(row["id_forma_pago"]) : 0
                    },
                    Detalles = new List<DetalleFactura>()
                };
            }

            if (factura != null)
            {
                // 2) Traer los detalles de esta factura
                var paramDet = new List<ParameterSQL>()
        {
            new ParameterSQL("@nro_factura", factura.Nro)
        };

                var dtDetalles = DataHelper.GetInstance().ExecuteSPQuery("SP_RECUPERAR_DETALLES", paramDet);

                foreach (DataRow drow in dtDetalles.Rows)
                {
                    var detalle = new DetalleFactura
                    {
                        idDetalle = Convert.ToInt32(drow["id_detalle"]),
                        Cantidad = Convert.ToInt32(drow["cantidad"]),
                        Precio = Convert.ToDouble(drow["precio_detalle"]),
                        Articulo = new Articulo
                        {
                            Id = Convert.ToInt32(drow["id_articulo"]),
                            Nombre = drow.Table.Columns.Contains("nombre_articulo") ? drow["nombre_articulo"].ToString() : string.Empty
                        }
                    };

                    factura.Detalles.Add(detalle);
                }
            }

            return factura;
        }


        public bool Update(Factura factura)
        {
            bool result = true;
            var param = new List<ParameterSQL>()
            {
                new ParameterSQL("@cliente", factura.Cliente),
                new ParameterSQL("@id_forma_pago",factura.FormaPago.Id),
                new ParameterSQL("@nro_factura",factura.Nro)
            };
            var filas = DataHelper.GetInstance().ExecuteNoQueryTransaction("SP_UPDATEAR_FACTURA",param, _transaction,_connection);
            if(filas == 0)
                result = false;

            foreach (var detail in factura.Detalles)
            {
                var paramD = new List<ParameterSQL>()
                 {
                     new ParameterSQL("@id_detalle",detail.idDetalle),
                     new ParameterSQL("@nro_factura",factura.Nro),
                     new ParameterSQL("@id_articulo",detail.Articulo.Id),
                     new ParameterSQL("@cantidad",detail.Cantidad),
                     new ParameterSQL("@precio_detalle",detail.Precio)
                 };
                int filas2 = DataHelper.GetInstance().ExecuteNoQueryTransaction("SP_INSERTAR_DETALLE", paramD, _transaction, _connection);
                if (filas2 == 0)
                    return false;

            }


            return result;
        }
    }
}
