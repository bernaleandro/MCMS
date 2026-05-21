using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BE;

namespace DAL
{
    public class DAL_Centro
    {
        public Centro Datos()
        {
            Centro centro = new Centro();

            try
            {
                using (SqlConnection connection = new SqlConnection(DBMCMS.sqlstring))
                {
                    connection.Open();

                    string query = "SELECT Nombre, Telefono, Correo, Direccion, Director FROM CENTRO WHERE IDCentro = 1";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.CommandType = CommandType.Text;

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            centro = new Centro()
                            {
                                Nombre = reader["Nombre"].ToString(),
                                Telefono = reader["Telefono"].ToString(),
                                Direccion = reader["Direccion"].ToString(),
                                Correo = reader["Correo"].ToString(),
                                Director = reader["Director"].ToString(),
                            };
                        }
                    }
                }
            }

            catch
            {
                centro = new Centro();
            }

            return centro;
        }

        public bool Modificar(Centro centro)
        {
            bool respuesta = true;

            try
            {
                using (SqlConnection connection = new SqlConnection(DBMCMS.sqlstring))
                {
                    connection.Open();

                    StringBuilder query = new StringBuilder();
                    query.AppendLine("UPDATE CENTRO SET Nombre = @Nombre, Telefono = @Telefono, Correo = @Correo, Direccion = @Direccion, Director = @Director");
                    query.AppendLine("WHERE IDCentro = 1");

                    SqlCommand command = new SqlCommand(query.ToString(), connection);
                    command.Parameters.AddWithValue("@Nombre", centro.Nombre);
                    command.Parameters.AddWithValue("@Telefono", centro.Telefono);
                    command.Parameters.AddWithValue("@Correo", centro.Correo);
                    command.Parameters.AddWithValue("@Direccion", centro.Direccion);
                    command.Parameters.AddWithValue("@Director", centro.Director);

                    command.CommandType = CommandType.Text;

                    if (command.ExecuteNonQuery() < 1)
                    {
                        respuesta = false;
                    }
                }
            }

            catch (Exception e)
            {
                respuesta = false;
            }

            return respuesta;
        }
    }
}
