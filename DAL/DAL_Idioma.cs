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
    public class DAL_Idioma
    {
        public List<Idioma> ToList()
        {
            List<Idioma> list = new List<Idioma>();

            using (SqlConnection connection = new SqlConnection(DBMCMS.sqlstring))
            {
                try
                {
                    StringBuilder query = new StringBuilder();
                    query.AppendLine("SELECT IDIdioma, NombreIdioma, CultureInfo FROM IDIOMA");

                    SqlCommand command = new SqlCommand(query.ToString(), connection);
                    command.CommandType = CommandType.Text;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Idioma()
                            {
                                IDIdioma = Convert.ToInt32(reader["IDIdioma"]),
                                NombreIdioma = reader["NombreIdioma"].ToString(),
                                CultureInfo = reader["CultureInfo"].ToString(),
                            });
                        }
                    }
                }

                catch (Exception ex)
                {
                    list = new List<Idioma>();
                }
            }

            return list;
        }
    }
}
