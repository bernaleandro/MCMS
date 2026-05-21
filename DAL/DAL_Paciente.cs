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
    public class DAL_Paciente
    {
        public List<Paciente> ToList()
        {
            List<Paciente> list = new List<Paciente>();

            using (SqlConnection connection = new SqlConnection(DBMCMS.sqlstring))
            {
                try
                {
                    StringBuilder query = new StringBuilder();
                    query.AppendLine("SELECT p.IDPaciente, p.Documento, p.Nombre, p.Apellido, p.Sexo, p.Email, p.Telefono, p.Direccion, p.ObraSocial, p.IDFicha, f.Alergias, f.Altura, f.Enfermedades, f.Operaciones, f.Peso, f.TipoSangre FROM PACIENTE p");
                    query.AppendLine("INNER JOIN FICHA f ON f.IDFicha = p.IDFicha");

                    SqlCommand command = new SqlCommand(query.ToString(), connection);
                    command.CommandType = CommandType.Text;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Paciente()
                            {
                                IDPaciente = Convert.ToInt32(reader["IDPaciente"]),
                                Documento = reader["Documento"].ToString(),
                                Nombre = reader["Nombre"].ToString(),
                                Apellido = reader["Apellido"].ToString(),
                                Sexo = reader["Sexo"].ToString(),
                                Email = reader["Email"].ToString(),
                                Telefono = reader["Telefono"].ToString(),
                                Direccion = reader["Direccion"].ToString(),
                                ObraSocial = reader["ObraSocial"].ToString(),
                                objFicha = new Ficha_Medica()
                                {
                                    IDFicha = Convert.ToInt32(reader["IDFicha"]),
                                    Altura = Convert.ToDecimal(reader["Altura"]),
                                    Peso = Convert.ToDecimal(reader["Peso"]),
                                    TipoSangre = reader["TipoSangre"].ToString(),
                                }
                            });
                        }
                    }
                }

                catch (Exception ex)
                {
                    list = new List<Paciente>();
                }
            }

            return list;
        }

        public int RegistrarPaciente(Paciente objPac, Ficha_Medica objFM)
        {
            int new_idpaciente = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(DBMCMS.sqlstring))
                {
                    SqlCommand command = new SqlCommand("SP_REGISTRARPACIENTE".ToString(), connection);

                    command.Parameters.AddWithValue("Documento", objPac.Documento);
                    command.Parameters.AddWithValue("Nombre", objPac.Nombre);
                    command.Parameters.AddWithValue("Apellido", objPac.Apellido);
                    command.Parameters.AddWithValue("Sexo", objPac.Sexo);
                    command.Parameters.AddWithValue("Email", objPac.Email);
                    command.Parameters.AddWithValue("Telefono", objPac.Telefono);
                    command.Parameters.AddWithValue("Direccion", objPac.Direccion);
                    command.Parameters.AddWithValue("ObraSocial", objPac.ObraSocial);

                    command.Parameters.AddWithValue("Altura", objFM.Altura);
                    command.Parameters.AddWithValue("Peso", objFM.Peso);
                    command.Parameters.AddWithValue("TipoSangre", objFM.TipoSangre);
                    command.Parameters.AddWithValue("IDFicha", objFM.IDFicha);

                    command.Parameters.Add("IDgenerado", SqlDbType.Int).Direction = ParameterDirection.Output;

                    command.CommandType = CommandType.StoredProcedure;

                    connection.Open();

                    command.ExecuteNonQuery();
                    new_idpaciente = Convert.ToInt32(command.Parameters["IDgenerado"].Value);
                }
            }

            catch (Exception ex)
            {
                new_idpaciente = 0;
            }

            return new_idpaciente;
        }

        public bool ModificarPaciente(Paciente objPac, Ficha_Medica objFM)
        {
            bool respuesta = false;

            try
            {
                using (SqlConnection connection = new SqlConnection(DBMCMS.sqlstring))
                {
                    SqlCommand command = new SqlCommand("SP_MODIFICARPACIENTE".ToString(), connection);

                    command.Parameters.AddWithValue("IDPaciente", objPac.IDPaciente);
                    command.Parameters.AddWithValue("Documento", objPac.Documento);
                    command.Parameters.AddWithValue("Nombre", objPac.Nombre);
                    command.Parameters.AddWithValue("Apellido", objPac.Apellido);
                    command.Parameters.AddWithValue("Sexo", objPac.Sexo);
                    command.Parameters.AddWithValue("Email", objPac.Email);
                    command.Parameters.AddWithValue("Telefono", objPac.Telefono);
                    command.Parameters.AddWithValue("Direccion", objPac.Direccion);
                    command.Parameters.AddWithValue("ObraSocial", objPac.ObraSocial);

                    command.Parameters.AddWithValue("Altura", objFM.Altura);
                    command.Parameters.AddWithValue("Peso", objFM.Peso);
                    command.Parameters.AddWithValue("TipoSangre", objFM.TipoSangre);
                    command.Parameters.AddWithValue("IDFicha", objFM.IDFicha);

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

        public bool EliminarPaciente(Paciente objPac, Ficha_Medica objFM)
        {
            bool respuesta = false;

            try
            {
                using (SqlConnection connection = new SqlConnection(DBMCMS.sqlstring))
                {
                    SqlCommand command = new SqlCommand("SP_ELIMINARPACIENTE".ToString(), connection);

                    command.Parameters.AddWithValue("IDPaciente", objPac.IDPaciente);
                    command.Parameters.AddWithValue("IDFicha", objFM.IDFicha);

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
