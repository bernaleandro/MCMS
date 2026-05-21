using BE;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class DAL_Observaciones
    {
        public List<Observaciones> ToList(int IDFicha)
        {
            List<Observaciones> list = new List<Observaciones>();

            using (SqlConnection connection = new SqlConnection(DBMCMS.sqlstring))
            {
                try
                {
                    StringBuilder query = new StringBuilder();
                    query.AppendLine("SELECT IDObservacion, IDFicha, Tipo, Nombre FROM OBSERVACIONES WHERE IDFicha = @IDFicha");

                    SqlCommand command = new SqlCommand(query.ToString(), connection);

                    command.Parameters.AddWithValue("@IDFicha", IDFicha);

                    command.CommandType = CommandType.Text;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Observaciones()
                            {
                                IDObservaciones = Convert.ToInt32(reader["IDObservacion"]),
                                Tipo = reader["Tipo"].ToString(),
                                Nombre = reader["Nombre"].ToString(),
                                objFicha = new Ficha_Medica()
                                {
                                    IDFicha = Convert.ToInt32(reader["IDFicha"])
                                }
                            });
                        }
                    }
                }

                catch (Exception ex)
                {
                    list = new List<Observaciones>();
                }
            }

            return list;
        }

        public int Agregar(Observaciones objObs) 
        {
            int new_id = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(DBMCMS.sqlstring))
                {
                    SqlCommand command = new SqlCommand("SP_AGREGAROBSERVACION".ToString(), connection);

                    command.Parameters.AddWithValue("Tipo", objObs.Tipo);
                    command.Parameters.AddWithValue("Nombre", objObs.Nombre);
                    command.Parameters.AddWithValue("IDFicha", objObs.objFicha.IDFicha);

                    command.Parameters.Add("IDgenerado", SqlDbType.Int).Direction = ParameterDirection.Output;

                    command.CommandType = CommandType.StoredProcedure;

                    connection.Open();

                    command.ExecuteNonQuery();
                    new_id = Convert.ToInt32(command.Parameters["IDgenerado"].Value);
                }
            }

            catch (Exception ex)
            {
                new_id = 0;
            }

            return new_id;
        }

        public bool Eliminar(Observaciones objObs)
        {
            bool respuesta = false;

            try
            {
                using (SqlConnection connection = new SqlConnection(DBMCMS.sqlstring))
                {
                    SqlCommand command = new SqlCommand("SP_ELIMINAROBSERVACION".ToString(), connection);

                    command.Parameters.AddWithValue("IDObservacion", objObs.IDObservaciones);

                    command.Parameters.Add("Respuesta", SqlDbType.Int).Direction = ParameterDirection.Output;

                    command.CommandType = CommandType.StoredProcedure;

                    connection.Open();

                    command.ExecuteNonQuery();
                    respuesta = Convert.ToBoolean(command.Parameters["Respuesta"].Value);
                }
            }

            catch (Exception ex)
            {
                respuesta = false;
            }

            return respuesta;
        }
    }
}
