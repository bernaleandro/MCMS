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
    public class DAL_Usuario
    {
        public List<Usuario> ToList()
        {
            List<Usuario> list = new List<Usuario>();

            using(SqlConnection connection = new SqlConnection(DBMCMS.sqlstring))
            {
                try
                {
                    StringBuilder query = new StringBuilder();
                    query.AppendLine("SELECT u.IDUsuario, u.Documento, u.Nombre, u.Apellido, u.Sexo, u.Email, u.Clave, u.Telefono, u.Estado, u.IntentosFallidos, r.IDRol, r.Descripcion, u.Profesional, u.DVH FROM USUARIO u");
                    query.AppendLine("INNER JOIN ROL r ON r.IDRol = u.IDRol");

                    SqlCommand command = new SqlCommand(query.ToString(), connection);
                    command.CommandType = CommandType.Text;

                    connection.Open();

                    using(SqlDataReader reader = command.ExecuteReader())
                    {
                        while(reader.Read())
                        {
                            list.Add(new Usuario()
                            {
                                IDUsuario = Convert.ToInt32(reader["IDUsuario"]),
                                Documento = reader["Documento"].ToString(),
                                Nombre = reader["Nombre"].ToString(),
                                Apellido = reader["Apellido"].ToString(),
                                Sexo = reader["Sexo"].ToString(),
                                Email = reader["Email"].ToString(),
                                Clave = reader["Clave"].ToString(),
                                Telefono = reader["Telefono"].ToString(),
                                Estado = Convert.ToBoolean(reader["Estado"]),
                                IntentosFallidos = Convert.ToInt32(reader["IntentosFallidos"]),
                                Profesional = Convert.ToBoolean(reader["Profesional"]),
                                DVH = reader["DVH"].ToString(),
                                objRol = new Rol()
                                {
                                    IDRol = Convert.ToInt32(reader["IDRol"]),
                                    Descripcion = reader["Descripcion"].ToString()
                                }
                            });
                        }
                    }
                }

                catch (Exception ex)
                {
                    list = new List<Usuario>();
                }
            }

            return list;
        }

        public int RegistrarUsuario(Usuario objUsu)
        {
            int new_idusuario = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(DBMCMS.sqlstring))
                {
                    SqlCommand command = new SqlCommand("SP_REGISTRARUSUARIO".ToString(), connection);

                    command.Parameters.AddWithValue("Documento", objUsu.Documento);
                    command.Parameters.AddWithValue("Nombre", objUsu.Nombre);
                    command.Parameters.AddWithValue("Apellido", objUsu.Apellido);
                    command.Parameters.AddWithValue("Sexo", objUsu.Sexo);
                    command.Parameters.AddWithValue("Email", objUsu.Email);
                    command.Parameters.AddWithValue("Clave", objUsu.Clave);
                    command.Parameters.AddWithValue("Telefono", objUsu.Telefono);
                    command.Parameters.AddWithValue("IDRol", objUsu.objRol.IDRol);
                    command.Parameters.AddWithValue("Estado", objUsu.Estado);
                    command.Parameters.AddWithValue("Profesional", objUsu.Profesional);
                    command.Parameters.AddWithValue("DVH", objUsu.DVH);

                    command.Parameters.Add("IDgenerado", SqlDbType.Int).Direction = ParameterDirection.Output;

                    command.CommandType = CommandType.StoredProcedure;

                    connection.Open();

                    command.ExecuteNonQuery();
                    new_idusuario = Convert.ToInt32(command.Parameters["IDgenerado"].Value);
                }
            }

            catch (Exception ex)
            {
                new_idusuario = 0;
            }

            return new_idusuario;
        }

        public bool ModificarUsuario(Usuario objUsu)
        {
            bool respuesta = false;

            try
            {
                using (SqlConnection connection = new SqlConnection(DBMCMS.sqlstring))
                {
                    SqlCommand command = new SqlCommand("SP_MODIFICARUSUARIO".ToString(), connection);

                    command.Parameters.AddWithValue("IDUsuario", objUsu.IDUsuario);
                    command.Parameters.AddWithValue("Documento", objUsu.Documento);
                    command.Parameters.AddWithValue("Nombre", objUsu.Nombre);
                    command.Parameters.AddWithValue("Apellido", objUsu.Apellido);
                    command.Parameters.AddWithValue("Sexo", objUsu.Sexo);
                    command.Parameters.AddWithValue("Email", objUsu.Email);
                    command.Parameters.AddWithValue("Clave", objUsu.Clave);
                    command.Parameters.AddWithValue("Telefono", objUsu.Telefono);
                    command.Parameters.AddWithValue("IDRol", objUsu.objRol.IDRol);
                    command.Parameters.AddWithValue("Estado", objUsu.Estado);
                    command.Parameters.AddWithValue("IntentosFallidos", objUsu.IntentosFallidos);
                    command.Parameters.AddWithValue("DVH", objUsu.DVH);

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

        public bool EliminarUsuario(Usuario objUsu)
        {
            bool respuesta = false;

            try
            {
                using (SqlConnection connection = new SqlConnection(DBMCMS.sqlstring))
                {
                    SqlCommand command = new SqlCommand("SP_ELIMINARUSUARIO".ToString(), connection);

                    command.Parameters.AddWithValue("IDUsuario", objUsu.IDUsuario);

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

        public bool ContadorIntentos(int IDUsuario)
        {
            bool respuesta = false;

            try
            {
                using (SqlConnection connection = new SqlConnection(DBMCMS.sqlstring))
                {
                    SqlCommand command = new SqlCommand("SP_INTENTOSFALLIDOS".ToString(), connection);

                    command.Parameters.AddWithValue("IDUsuario", IDUsuario);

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

        public bool Bloquear(int IDUsuario)
        {
            bool respuesta = false;

            try
            {
                using (SqlConnection connection = new SqlConnection(DBMCMS.sqlstring))
                {
                    SqlCommand command = new SqlCommand("SP_BLOQUEAR".ToString(), connection);

                    command.Parameters.AddWithValue("IDUsuario", IDUsuario);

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

        public bool Desbloquear(int IDUsuario)
        {
            bool respuesta = false;

            try
            {
                using (SqlConnection connection = new SqlConnection(DBMCMS.sqlstring))
                {
                    SqlCommand command = new SqlCommand("SP_DESBLOQUEAR".ToString(), connection);

                    command.Parameters.AddWithValue("IDUsuario", IDUsuario);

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
