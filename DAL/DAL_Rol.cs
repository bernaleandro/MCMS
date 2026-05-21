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
    public class DAL_Rol
    {
        public List<Rol> ToList()
        {
            List<Rol> list = new List<Rol>();

            using (SqlConnection connection = new SqlConnection(DBMCMS.sqlstring))
            {
                try
                {
                    StringBuilder query = new StringBuilder();
                    query.AppendLine("SELECT IDRol, Descripcion FROM ROL");

                    SqlCommand command = new SqlCommand(query.ToString(), connection);
                    command.CommandType = CommandType.Text;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Rol()
                            {
                                IDRol = Convert.ToInt32(reader["IDRol"]),
                                Descripcion = reader["Descripcion"].ToString()
                            });
                        }
                    }
                }

                catch (Exception ex)
                {
                    list = new List<Rol>();
                }
            }

            return list;
        }

        public int Crear(Rol objRol)
        {
            int new_id = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(DBMCMS.sqlstring))
                {
                    SqlCommand command = new SqlCommand("SP_CREARROL".ToString(), connection);

                    command.Parameters.AddWithValue("Descripcion", objRol.Descripcion);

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

        public bool Eliminar(int IDRol)
        {
            bool respuesta = false;

            try
            {
                using (SqlConnection connection = new SqlConnection(DBMCMS.sqlstring))
                {
                    SqlCommand command = new SqlCommand("SP_ELIMINARROL".ToString(), connection);

                    command.Parameters.AddWithValue("IDRol", IDRol);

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
