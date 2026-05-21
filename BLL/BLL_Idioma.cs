using BE;
using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class BLL_Idioma
    {
        private DAL_Idioma objDAL = new DAL_Idioma();

        public List<Idioma> ToList()
        {
            return objDAL.ToList();
        }
    }
}
