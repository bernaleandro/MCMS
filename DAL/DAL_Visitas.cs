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
    public class DAL_Visita
    {
        public List<Visita> ToList(int IDPaciente)
        {
            List<Visita> list = new List<Visita>();

            using (SqlConnection connection = new SqlConnection(DBMCMS.sqlstring))
            {
                try
                {
                    StringBuilder query = new StringBuilder();
                    query.AppendLine("SELECT v.IDVisita, v.IDPaciente, v.IDProfesional, pr.Especialidad, pr.IDUsuario, u.Apellido, u.Nombre, v.Motivo, v.FechaRegistro FROM VISITA v");
                    query.AppendLine("INNER JOIN PACIENTE pa ON pa.IDPaciente = v.IDPaciente");
                    query.AppendLine("INNER JOIN PROFESIONAL pr ON pr.IDProfesional = t.IDProfesional");
                    query.AppendLine("INNER JOIN USUARIO u ON u.IDUsuario = pr.IDUsuario");
                    query.AppendLine("WHERE t.IDPaciente = @IDPaciente");

                    SqlCommand command = new SqlCommand(query.ToString(), connection);

                    command.Parameters.AddWithValue("@IDPaciente", IDPaciente);

                    command.CommandType = CommandType.Text;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Visita()
                            {
                                IDVisita = Convert.ToInt32(reader["IDTurno"]),
                                FechaRegistro = Convert.ToDateTime(reader["FechaRegistro"]),
                                Motivo = reader["Motivo"].ToString(),
                                objPaciente = new Paciente()
                                {
                                    IDPaciente = Convert.ToInt32(reader["IDPaciente"])
                                },
                                objProfesional = new Profesional()
                                {
                                    IDProfesional = Convert.ToInt32(reader["IDProfesional"]),
                                    Especialidad = reader["Especialidad"].ToString(),
                                    objUsuario = new Usuario()
                                    {
                                        IDUsuario = Convert.ToInt32(reader["IDUsuario"]),
                                        Nombre = reader["Nombre"].ToString(),
                                        Apellido = reader["Apellido"].ToString(),
                                    }
                                }
                            });
                        }
                    }
                }

                catch (Exception ex)
                {
                    list = new List<Visita>();
                }
            }

            return list;
        }

        public int Agregar(Visita objVis)
        {
            int new_id = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(DBMCMS.sqlstring))
                {
                    SqlCommand command = new SqlCommand("SP_AGREGARVISITA".ToString(), connection);

                    command.Parameters.AddWithValue("IDPaciente", objVis.objPaciente.IDPaciente);
                    command.Parameters.AddWithValue("IDProfesional", objVis.objProfesional.IDProfesional);
                    command.Parameters.AddWithValue("Motivo", objVis.Motivo);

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
