using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Interfaces;
using Seguridad_Servicios.Patron_Composite;

namespace Seguridad_Servicios
{
    public class SessionManager
    {
        // SINGLETON

        public IUsuario user;
        public SessionManager _session;

        private bool IsLoggedIn()
        {
            return user != null;
        }

        public void Login(IUsuario user)
        {
            _session.user = user;
        }
        public void Logout()
        {
            _session.user = null;
        }

        // COMPOSITE

        bool IsInRole(Componente c, TipoPermiso permiso, bool existe)
        {
            if (c.Permiso.Equals(permiso))
            {
                existe = true;
            }

            else
            {
                foreach(var item in c.Childs)
                {
                    existe = IsInRole(item, permiso, existe);

                    if (existe)
                    {
                        return true;
                    }
                }
            }

            return existe;
        }
    }
}
