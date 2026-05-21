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
    public class DAL_Manager
    {      
        public List<Manager> ToList()
        {
            List<Manager> list = new List<Manager>();

            using (SqlConnection connection = new SqlConnection(DBMCMS.sqlstring))
            {
                try
                {
                    StringBuilder query = new StringBuilder();
                    query.AppendLine("SELECT m.IDUsuario, m.IDIdioma, i.CultureInfo FROM MANAGER m");
                    query.AppendLine("INNER JOIN IDIOMA i ON m.IDIdioma = i.IDIdioma");

                    SqlCommand command = new SqlCommand(query.ToString(), connection);
                    command.CommandType = CommandType.Text;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Manager()
                            {
                                objUsuario = new Usuario()
                                {
                                    IDUsuario = Convert.ToInt32(reader["IDUsuario"]),
                                },
                                objIdioma = new Idioma()
                                {
                                    IDIdioma = Convert.ToInt32(reader["IDIdioma"]),
                                    CultureInfo = reader["CultureInfo"].ToString()
                                }
                            });
                        }
                    }
                }

                catch (Exception ex)
                {
                    list = new List<Manager>();
                }
            }

            return list;
        }

        public bool Cambiar(Manager manager)
        {
            bool respuesta = true;

            try
            {
                using (SqlConnection connection = new SqlConnection(DBMCMS.sqlstring))
                {
                    SqlCommand command = new SqlCommand("SP_MANAGER".ToString(), connection);

                    command.Parameters.AddWithValue("@IDUsuario", manager.objUsuario.IDUsuario);
                    command.Parameters.AddWithValue("@IDIdioma", manager.objIdioma.IDIdioma);

                    command.Parameters.Add("Respuesta", SqlDbType.Int).Direction = ParameterDirection.Output;

                    command.CommandType = CommandType.StoredProcedure;

                    connection.Open();

                    command.ExecuteNonQuery();
                    respuesta = Convert.ToBoolean(command.Parameters["Respuesta"].Value);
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
