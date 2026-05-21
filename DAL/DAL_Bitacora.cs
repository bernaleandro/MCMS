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
    public class DAL_Bitacora
    {
        public List<Bitacora> ToList()
        {
            List<Bitacora> list = new List<Bitacora>();

            using (SqlConnection connection = new SqlConnection(DBMCMS.sqlstring))
            {
                try
                {
                    StringBuilder query = new StringBuilder();
                    query.AppendLine("SELECT b.IDUsuario, u.Nombre, u.Apellido, b.Modulo, b.Accion, b.Criticidad, b.FechaRegistro FROM BITACORA b");
                    query.AppendLine("INNER JOIN USUARIO u ON u.IDUsuario = b.IDUsuario");
                    query.AppendLine("ORDER BY FechaRegistro DESC");

                    SqlCommand command = new SqlCommand(query.ToString(), connection);

                    command.CommandType = CommandType.Text;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Bitacora()
                            {
                                Modulo = reader["Modulo"].ToString(),
                                Accion = reader["Accion"].ToString(),
                                FechaRegistro = Convert.ToDateTime(reader["FechaRegistro"]),
                                Criticidad = Convert.ToInt32(reader["Criticidad"]),
                                objUsuario = new Usuario()
                                {
                                    IDUsuario = Convert.ToInt32(reader["IDUsuario"]),
                                    Nombre = reader["Nombre"].ToString(),
                                    Apellido = reader["Apellido"].ToString(),
                                }
                            });
                        }
                    }
                }

                catch (Exception ex)
                {
                    list = new List<Bitacora>();
                }
            }

            return list;
        }

        public int Registrar(Bitacora objBit)
        {
            int new_id = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(DBMCMS.sqlstring))
                {
                    SqlCommand command = new SqlCommand("SP_REGISTRARBITACORA".ToString(), connection);

                    command.Parameters.AddWithValue("IDUsuario", objBit.objUsuario.IDUsuario);
                    command.Parameters.AddWithValue("Modulo", objBit.Modulo);
                    command.Parameters.AddWithValue("Accion", objBit.Accion);
                    command.Parameters.AddWithValue("Criticidad", objBit.Criticidad);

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
    }
}
