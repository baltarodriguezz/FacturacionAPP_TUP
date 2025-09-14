using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FacturacionApp.Data.Utils
{
    public class DataHelper
    {
        private static DataHelper _instance;
        private SqlConnection _cnn;

        public DataHelper()
        {
            _cnn = new SqlConnection(Properties.Resources.cnn);
        }


        public static DataHelper GetInstance()
        {
            if (_instance == null)
            {
                _instance = new DataHelper();
            }
            return _instance;
        }

        public DataTable ExecuteSPQuery(string sp, List<ParameterSQL>? parametros)
        {
            DataTable dt = new DataTable();
            try
            {
                if (_cnn.State != ConnectionState.Open)
                {
                    _cnn.Open();
                }
                var cmd = new SqlCommand(sp, _cnn);
                cmd.CommandType = CommandType.StoredProcedure;
                if (parametros != null)
                {
                    foreach (var p in parametros)
                    {
                        cmd.Parameters.AddWithValue(p.Nombre, p.Valor);
                    }
                }
                dt.Load(cmd.ExecuteReader());
                _cnn.Close();
            }
            catch (Exception ex)
            {
                dt = null;
            }

            return dt;
        }

        public int ExecuteNoQuery(string sp, List<ParameterSQL>? parametros)
        {
            int filas = 0;
            try
            {
                _cnn.Open();
                var cmd = new SqlCommand(sp, _cnn);
                cmd.CommandType = CommandType.StoredProcedure;
                if(parametros != null)
                {
                    foreach (var p in parametros)
                    {
                        cmd.Parameters.AddWithValue(p.Nombre, p.Valor);
                    }
                }
                filas = cmd.ExecuteNonQuery();
                _cnn.Close();
            }

            catch (Exception ex)
            {
                filas = 0;
            }

            return filas;
        }

        public int ExecuteNoQueryTransaction(string sp, List<ParameterSQL>? parametros, SqlTransaction trans, SqlConnection cnn)
        {
            int filas = 0;

            try
            {
                using (var cmd = new SqlCommand(sp, cnn, trans))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    if (parametros != null)
                    {
                        foreach (var p in parametros)
                        {
                            if (p.Direction == ParameterDirection.Output)
                            {
                                var sqlParam = new SqlParameter(p.Nombre, p.TipoDato)
                                {
                                    Direction = ParameterDirection.Output
                                };
                                cmd.Parameters.Add(sqlParam);
                            }
                            else
                            {
                                cmd.Parameters.AddWithValue(p.Nombre, p.Valor ?? DBNull.Value);
                            }
                        }
                    }

                    filas = cmd.ExecuteNonQuery();

                    // Recuperar parámetros de salida
                    if (parametros != null)
                    {
                        foreach (SqlParameter sqlParam in cmd.Parameters)
                        {
                            if (sqlParam.Direction == ParameterDirection.Output)
                            {
                                var match = parametros.FirstOrDefault(x => x.Nombre == sqlParam.ParameterName);
                                if (match != null)
                                {
                                    match.Valor = sqlParam.Value;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                filas = 0;
                throw; // mejor relanzar la excepción para que el UnitOfWork haga rollback
            }

            return filas;
        }


        public SqlConnection GetConnection()
        {
            if (_cnn == null)
                _cnn = new SqlConnection(Properties.Resources.cnn);

            return _cnn;
        }
    }
}
