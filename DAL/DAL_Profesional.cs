using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BE;

namespace DAL
{
    public class DAL_Profesional
    {
        public List<Profesional> ToList()
        {
            List<Profesional> list = new List<Profesional>();

            using (SqlConnection connection = new SqlConnection(DBMCMS.sqlstring))
            {
                try
                {
                    StringBuilder query = new StringBuilder();
                    query.AppendLine("SELECT p.IDProfesional, u.Documento, u.Nombre, u.Apellido, u.Email, u.Sexo, u.Telefono, p.Especialidad, p.Consultorio, p.Matricula FROM PROFESIONAL p");
                    query.AppendLine("INNER JOIN USUARIO u ON p.IDUsuario = u.IDUsuario");

                    SqlCommand command = new SqlCommand(query.ToString(), connection);
                    command.CommandType = CommandType.Text;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Profesional()
                            {
                                IDProfesional = Convert.ToInt32(reader["IDProfesional"]),
                                Especialidad = reader["Especialidad"].ToString(),
                                Consultorio = reader["Consultorio"].ToString(),
                                Matricula = reader["Matricula"].ToString(),
                                objUsuario = new Usuario()
                                {
                                    Documento = reader["Documento"].ToString(),
                                    Nombre = reader["Nombre"].ToString(),
                                    Apellido = reader["Apellido"].ToString(),
                                    Email = reader["Email"].ToString(),
                                    Sexo = reader["Sexo"].ToString(),
                                    Telefono = reader["Telefono"].ToString()
                                }
                            });
                        }
                    }
                }

                catch (Exception ex)
                {
                    list = new List<Profesional>();
                }
            }

            return list;
        }

        public int RegistrarProfesional(Profesional objPro)
        {
            int new_idProfesional = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(DBMCMS.sqlstring))
                {
                    SqlCommand command = new SqlCommand("SP_REGISTRARPROFESIONAL".ToString(), connection);

                    command.Parameters.AddWithValue("Especialidad", objPro.Especialidad);
                    command.Parameters.AddWithValue("Consultorio", objPro.Consultorio);
                    command.Parameters.AddWithValue("Matricula", objPro.Matricula);
                    command.Parameters.AddWithValue("IDUsuario", objPro.objUsuario.IDUsuario);

                    command.Parameters.Add("IDgenerado", SqlDbType.Int).Direction = ParameterDirection.Output;

                    command.CommandType = CommandType.StoredProcedure;

                    connection.Open();

                    command.ExecuteNonQuery();
                    new_idProfesional = Convert.ToInt32(command.Parameters["IDgenerado"].Value);
                }
            }

            catch (Exception ex)
            {
                new_idProfesional = 0;
            }

            return new_idProfesional;
        }

        public bool ModificarProfesional(Profesional objPro)
        {
            bool respuesta = false;

            try
            {
                using (SqlConnection connection = new SqlConnection(DBMCMS.sqlstring))
                {
                    SqlCommand command = new SqlCommand("SP_MODIFICARPROFESIONAL".ToString(), connection);

                    command.Parameters.AddWithValue("IDProfesional", objPro.IDProfesional);
                    command.Parameters.AddWithValue("Especialidad", objPro.Especialidad);
                    command.Parameters.AddWithValue("Consultorio", objPro.Consultorio);
                    command.Parameters.AddWithValue("Matricula", objPro.Matricula);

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

        public bool EliminarProfesional(Profesional objPro)
        {
            bool respuesta = false;

            try
            {
                using (SqlConnection connection = new SqlConnection(DBMCMS.sqlstring))
                {
                    SqlCommand command = new SqlCommand("SP_ELIMINARPROFESIONAL".ToString(), connection);

                    command.Parameters.AddWithValue("IDUsuario", objPro.objUsuario.IDUsuario);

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
