using BE;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Remoting;

namespace DAL
{
    public class DAL_SessionManager
    {
        public List<SessionManager> ToList()
        {
            List<SessionManager> list = new List<SessionManager>();

            using (SqlConnection connection = new SqlConnection(DBMCMS.sqlstring))
            {
                try
                {
                    StringBuilder query = new StringBuilder();
                    query.AppendLine("SELECT sm.IDSession, u.IDUsuario, u.Nombre, u.Apellido, sm.StartSession, sm.EndSession, sm.Status FROM SESSIONMANAGER sm");
                    query.AppendLine("INNER JOIN USUARIO u ON u.IDUsuario = sm.IDUsuario");

                    SqlCommand command = new SqlCommand(query.ToString(), connection);
                    command.CommandType = CommandType.Text;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new SessionManager()
                            {
                                IDSession = Convert.ToInt32(reader["IDSession"]),
                                StartSession = Convert.ToDateTime(reader["StartSession"]),
                                EndSession = Convert.ToDateTime(reader["EndSession"]),
                                Status = Convert.ToBoolean(reader["Status"]),
                                objUsuario = new Usuario()
                                {
                                    IDUsuario = Convert.ToInt32(reader["IDUsuario"]),
                                    Nombre = reader["Nombre"].ToString(),
                                    Apellido = reader["Apellido"].ToString()
                                }
                            });
                        }
                    }
                }

                catch (Exception ex)
                {
                    list = new List<SessionManager>();
                }
            }

            return list;
        }

        public int IniciarSesion(int IDUsuario)
        {
            int new_id = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(DBMCMS.sqlstring))
                {
                    SqlCommand command = new SqlCommand("SP_INICIARSESION".ToString(), connection);

                    command.Parameters.AddWithValue("IDUsuario", IDUsuario);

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

        public bool FinalizarSesion(int IDUsuario)
        {
            bool respuesta = false;

            try
            {
                using (SqlConnection connection = new SqlConnection(DBMCMS.sqlstring))
                {
                    SqlCommand command = new SqlCommand("SP_FINALIZARSESION".ToString(), connection);

                    command.Parameters.AddWithValue("IDUsuario", IDUsuario);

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
