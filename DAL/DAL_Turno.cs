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
    public class DAL_Turno
    {
        public List<Turno> ToList()
        {
            List<Turno> list = new List<Turno>();

            using (SqlConnection connection = new SqlConnection(DBMCMS.sqlstring))
            {
                try
                {
                    StringBuilder query = new StringBuilder();
                    query.AppendLine("SELECT t.IDTurno, t.IDPaciente, pa.Nombre AS NombrePaciente, pa.Apellido AS ApellidoPaciente, pa.ObraSocial, t.IDProfesional, u.IDUsuario, u.Nombre AS NombreProfesional, u.Apellido AS ApellidoProfesional, pr.Especialidad, pr.Consultorio, t.Atencion, t.Precio, t.Fecha, t.Estado, t.Motivo FROM TURNO t");
                    query.AppendLine("INNER JOIN PACIENTE pa ON t.IDPaciente = pa.IDPaciente");
                    query.AppendLine("INNER JOIN PROFESIONAL pr ON t.IDProfesional = pr.IDProfesional");
                    query.AppendLine("INNER JOIN USUARIO u ON pr.IDUsuario = u.IDUsuario");
                    query.AppendLine("ORDER BY t.Fecha");

                    SqlCommand command = new SqlCommand(query.ToString(), connection);
                    command.CommandType = CommandType.Text;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Turno()
                            {
                                IDTurno = Convert.ToInt32(reader["IDTurno"]),
                                Fecha = Convert.ToDateTime(reader["Fecha"]),
                                Motivo = reader["Motivo"].ToString(),
                                Precio = Convert.ToDecimal(reader["Precio"]),
                                Atencion = reader["Atencion"].ToString(),
                                Estado = reader["Estado"].ToString(),
                                objPaciente = new Paciente()
                                {
                                    IDPaciente = Convert.ToInt32(reader["IDPaciente"]),
                                    Nombre = reader["NombrePaciente"].ToString(),
                                    Apellido = reader["ApellidoPaciente"].ToString(),
                                    ObraSocial = reader["ObraSocial"].ToString()
                                },
                                objProfesional = new Profesional()
                                {
                                    IDProfesional = Convert.ToInt32(reader["IDProfesional"]),
                                    Especialidad = reader["Especialidad"].ToString(),
                                    Consultorio = reader["Consultorio"].ToString(),
                                    objUsuario = new Usuario()
                                    {
                                        IDUsuario = Convert.ToInt32(reader["IDUsuario"]),
                                        Nombre = reader["NombreProfesional"].ToString(),
                                        Apellido = reader["ApellidoProfesional"].ToString(),
                                    }
                                }
                            });
                        }
                    }
                }

                catch (Exception ex)
                {
                    list = new List<Turno>();
                }
            }

            return list;
        }

        public int Crear(Turno objTur)
        {
            int newid = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(DBMCMS.sqlstring))
                {
                    SqlCommand command = new SqlCommand("SP_REGISTRARTURNO".ToString(), connection);

                    command.Parameters.AddWithValue("IDProfesional", objTur.objProfesional.IDProfesional);
                    command.Parameters.AddWithValue("IDPaciente", objTur.objPaciente.IDPaciente);
                    command.Parameters.AddWithValue("Motivo", objTur.Motivo);
                    command.Parameters.AddWithValue("Fecha", objTur.Fecha);
                    command.Parameters.AddWithValue("Precio", objTur.Precio);
                    command.Parameters.AddWithValue("Atencion", objTur.Atencion);
                    command.Parameters.AddWithValue("Estado", objTur.Estado);

                    command.Parameters.Add("IDgenerado", SqlDbType.Int).Direction = ParameterDirection.Output;

                    command.CommandType = CommandType.StoredProcedure;

                    connection.Open();

                    command.ExecuteNonQuery();
                    newid = Convert.ToInt32(command.Parameters["IDgenerado"].Value);
                }
            }

            catch (Exception ex)
            {
                newid = 0;
            }

            return newid;
        }

        public bool ModificarEstado(Turno objTur)
        {
            bool respuesta = false;

            try
            {
                using (SqlConnection connection = new SqlConnection(DBMCMS.sqlstring))
                {
                    SqlCommand command = new SqlCommand("SP_ESTADOTURNO".ToString(), connection);

                    command.Parameters.AddWithValue("IDTurno", objTur.IDTurno);
                    command.Parameters.AddWithValue("Estado", objTur.Estado);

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

        public bool Eliminar(Turno objTur)
        {
            bool respuesta = false;

            try
            {
                using (SqlConnection connection = new SqlConnection(DBMCMS.sqlstring))
                {
                    SqlCommand command = new SqlCommand("SP_ELIMINARTURNO".ToString(), connection);

                    command.Parameters.AddWithValue("IDTurno", objTur.IDTurno);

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
