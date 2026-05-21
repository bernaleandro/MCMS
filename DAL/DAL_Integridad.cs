using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class DAL_Integridad
    {
        public string ObtenerDVV(string tabla)
        {
            string dvv = "";
            using (SqlConnection connection = new SqlConnection(DBMCMS.sqlstring))
            {
                string query = "SELECT DVV FROM INTEGRIDAD WHERE TABLA = @tabla";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@tabla", tabla);
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null) dvv = result.ToString();
            }
            return dvv;
        }

        public void ActualizarDVV(string tabla, string dvv)
        {
            using (SqlConnection connection = new SqlConnection(DBMCMS.sqlstring))
            {
                string query = "IF EXISTS (SELECT * FROM INTEGRIDAD WHERE TABLA = @tabla) " +
                               "UPDATE INTEGRIDAD SET DVV = @dvv WHERE TABLA = @tabla " +
                               "ELSE INSERT INTO INTEGRIDAD (TABLA, DVV) VALUES (@tabla, @dvv)";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@tabla", tabla);
                command.Parameters.AddWithValue("@dvv", dvv);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }
    }
}
