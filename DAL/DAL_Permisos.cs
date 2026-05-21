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
    public class DAL_Permisos
    {
        public List<Permisos> ToList(int IDRol)
        {
            List<Permisos> list = new List<Permisos>();

            using (SqlConnection connection = new SqlConnection(DBMCMS.sqlstring))
            {
                try
                {
                    StringBuilder query = new StringBuilder();
                    query.AppendLine("SELECT pe.IDPermiso, pe.IDRol, pe.IDPatente, pa.NombrePatente, pe.SoloLectura FROM PERMISO pe");
                    query.AppendLine("INNER JOIN PATENTES pa ON pa.IDPatente = pe.IDPatente");
                    query.AppendLine("WHERE IDRol = @IDRol");

                    SqlCommand command = new SqlCommand(query.ToString(), connection);

                    command.Parameters.AddWithValue("@IDRol", IDRol);

                    command.CommandType = CommandType.Text;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Permisos()
                            {
                                IDPermiso = Convert.ToInt32(reader["IDPermiso"]),
                                SoloLectura = Convert.ToBoolean(reader["SoloLectura"]),
                                objRol = new Rol()
                                {
                                    IDRol = Convert.ToInt32(reader["IDRol"]),
                                },
                                objPatentes = new Patentes()
                                {
                                    IDPatente = Convert.ToInt32(reader["IDPatente"]),
                                    NombrePatente = reader["NombrePatente"].ToString(),
                                }
                            });
                        }
                    }
                }

                catch (Exception ex)
                {
                    list = new List<Permisos>();
                }
            }

            return list;
        }

        public int Agregar(Permisos objPer)
        {
            int new_id = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(DBMCMS.sqlstring))
                {
                    SqlCommand command = new SqlCommand("SP_AGREGARPERMISO".ToString(), connection);

                    command.Parameters.AddWithValue("IDRol", objPer.objRol.IDRol);
                    command.Parameters.AddWithValue("IDPatente", objPer.objPatentes.IDPatente);
                    command.Parameters.AddWithValue("SoloLectura", objPer.SoloLectura);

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

        public bool Eliminar(Permisos objPer)
        {
            bool respuesta = false;

            try
            {
                using (SqlConnection connection = new SqlConnection(DBMCMS.sqlstring))
                {
                    SqlCommand command = new SqlCommand("SP_ELIMINARPERMISO".ToString(), connection);

                    command.Parameters.AddWithValue("IDPermiso", objPer.IDPermiso);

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

        public bool ModificarLectura(Permisos objPer)
        {
            bool respuesta = false;

            try
            {
                using (SqlConnection connection = new SqlConnection(DBMCMS.sqlstring))
                {
                    SqlCommand command = new SqlCommand("SP_MODIFICARLECTURA".ToString(), connection);

                    command.Parameters.AddWithValue("IDPatente", objPer.objPatentes.IDPatente);
                    command.Parameters.AddWithValue("SoloLectura", objPer.SoloLectura);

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
