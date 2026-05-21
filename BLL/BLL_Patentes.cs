using BE;
using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class BLL_Patentes
    {
        private DAL_Patentes objDAL = new DAL_Patentes();

        public List<Patentes> ToList()
        {
            return objDAL.ToList(); // RETORNAR la lista que contiene los atributos de la clase Patentes de la DAL.
        }
    }
}
