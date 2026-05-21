using BE;
using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class BLL_SessionManager
    {
        private DAL_SessionManager objDAL = new DAL_SessionManager();

        public List<SessionManager> ToList()
        {
            return objDAL.ToList();
        }

        public int IniciarSesion(int IDUsuario)
        {
            return objDAL.IniciarSesion(IDUsuario);
        }

        public bool FinalizarSesion(int IDUsuario)
        {
            return objDAL.FinalizarSesion(IDUsuario);
        }
    }
}
