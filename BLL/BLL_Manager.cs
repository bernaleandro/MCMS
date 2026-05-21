using BE;
using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class BLL_Manager
    {
        private DAL_Manager objDAL = new DAL_Manager();

        public List<Manager> ToList()
        {
            return objDAL.ToList();
        }

        public bool Cambiar(Manager manager)
        {
            return objDAL.Cambiar(manager);
        }
    }
}
