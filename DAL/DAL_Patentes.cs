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
    public class DAL_Patentes
    {
        public List<Patentes> ToList()
        {
            List<Patentes> list = new List<Patentes>();

            using (SqlConnection connection = new SqlConnection(DBMCMS.sqlstring))
            {
                try
                {
                    StringBuilder query = new StringBuilder();
                    query.AppendLine("SELECT IDPatente, NombrePatente FROM PATENTES");

                    SqlCommand command = new SqlCommand(query.ToString(), connection);
                    command.CommandType = CommandType.Text;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Patentes()
                            {
                                IDPatente = Convert.ToInt32(reader["IDPatente"]),
                                NombrePatente = reader["NombrePatente"].ToString(),
                            });
                        }
                    }
                }

                catch (Exception ex)
                {
                    list = new List<Patentes>();
                }
            }

            return list;
        }
    }
}
