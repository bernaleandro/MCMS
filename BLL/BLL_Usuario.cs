using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BE;
using DAL;
using Seguridad_Servicios;

namespace BLL
{
    public class BLL_Usuario
    {
        private DAL_Usuario objDAL = new DAL_Usuario();
        private DAL_Integridad objDALIntegridad = new DAL_Integridad();

        public List<Usuario> ToList()
        {
            return objDAL.ToList();
        }

        public int RegistrarUsuario(Usuario objUsu)
        {
            objUsu.DVH = CalcularDVH(objUsu);
            int id = objDAL.RegistrarUsuario(objUsu);
            if (id > 0)
            {
                RecalcularDVV();
            }
            return id;
        }

        public bool ModificarUsuario(Usuario objUsu)
        {
            objUsu.DVH = CalcularDVH(objUsu);
            bool resp = objDAL.ModificarUsuario(objUsu);
            if (resp)
            {
                RecalcularDVV();
            }
            return resp;
        }

        public bool EliminarUsuario(Usuario objUsu)
        {
            bool resp = objDAL.EliminarUsuario(objUsu);
            if (resp)
            {
                RecalcularDVV();
            }
            return resp;
        }

        public string CalcularDVH(Usuario u)
        {
            string cadena = u.Documento + u.Nombre + u.Apellido + u.Sexo + u.Email + u.Clave + u.Telefono + u.objRol.IDRol.ToString() + u.Estado.ToString() + u.Profesional.ToString();
            return CryptoManger.Hash(cadena);
        }

        public void RecalcularDVV()
        {
            List<Usuario> usuarios = objDAL.ToList();
            long suma = 0;
            StringBuilder sb = new StringBuilder();

            foreach (var u in usuarios)
            {
                sb.Append(u.DVH);
            }

            string dvv = CryptoManger.Hash(sb.ToString());
            objDALIntegridad.ActualizarDVV("USUARIO", dvv);
        }

        public bool VerificarIntegridad()
        {
            List<Usuario> usuarios = objDAL.ToList();
            StringBuilder sb = new StringBuilder();
            bool integridadOK = true;

            foreach (var u in usuarios)
            {
                if (u.DVH != CalcularDVH(u))
                {
                    integridadOK = false;
                    break;
                }
                sb.Append(u.DVH);
            }

            if (integridadOK)
            {
                string dvvCalculado = CryptoManger.Hash(sb.ToString());
                string dvvBD = objDALIntegridad.ObtenerDVV("USUARIO");
                if (dvvCalculado != dvvBD)
                {
                    integridadOK = false;
                }
            }

            return integridadOK;
        }

        public bool ContadorIntentos(int IDUsuario)
        {
            bool resp = objDAL.ContadorIntentos(IDUsuario);
            if (resp)
            {
                Usuario u = objDAL.ToList().Find(x => x.IDUsuario == IDUsuario);
                ModificarUsuario(u); // Esto recalcula DVH/DVV porque cambió IntentosFallidos o Estado
            }
            return resp;
        }

        public bool Bloquear(int IDUsuario)
        {
            bool resp = objDAL.Bloquear(IDUsuario);
            if (resp)
            {
                Usuario u = objDAL.ToList().Find(x => x.IDUsuario == IDUsuario);
                ModificarUsuario(u);
            }
            return resp;
        }

        public bool Desbloquear(int IDUsuario)
        {
            bool resp = objDAL.Desbloquear(IDUsuario);
            if (resp)
            {
                Usuario u = objDAL.ToList().Find(x => x.IDUsuario == IDUsuario);
                ModificarUsuario(u);
            }
            return resp;
        }
    }
}
