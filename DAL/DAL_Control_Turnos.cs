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
    public class DAL_Control_Turnos
    {
        public List<Control_Turnos> ToList()
        {
            List<Control_Turnos> list = new List<Control_Turnos>();

            using (SqlConnection connection = new SqlConnection(DBMCMS.sqlstring))
            {
                try
                {
                    StringBuilder query = new StringBuilder();
                    query.AppendLine("SELECT IDTurno, Paciente, Profesional, FechaTurno, Estado, FechaRegistro FROM CONTROL_TURNOS");
                    query.AppendLine("ORDER BY FechaRegistro DESC");

                    SqlCommand command = new SqlCommand(query.ToString(), connection);
                    command.CommandType = CommandType.Text;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Control_Turnos()
                            {
                                IDTurno = Convert.ToInt32(reader["IDTurno"]),
                                Paciente = reader["Paciente"].ToString(),
                                Profesional = reader["Profesional"].ToString(),
                                Estado = reader["Estado"].ToString(),
                                FechaTurno = Convert.ToDateTime(reader["FechaTurno"]),
                                FechaRegistro = Convert.ToDateTime(reader["FechaRegistro"])
                            });
                        }
                    }
                }

                catch (Exception ex)
                {
                    list = new List<Control_Turnos>();
                }
            }

            return list;
        }

        public int Registrar(Control_Turnos objCon)
        {
            int new_id = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(DBMCMS.sqlstring))
                {
                    SqlCommand command = new SqlCommand("SP_REGISTRARCONTROL".ToString(), connection);

                    command.Parameters.AddWithValue("Paciente", objCon.Paciente);
                    command.Parameters.AddWithValue("Profesional", objCon.Profesional);
                    command.Parameters.AddWithValue("Estado", objCon.Estado);
                    command.Parameters.AddWithValue("FechaTurno", objCon.FechaTurno);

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
