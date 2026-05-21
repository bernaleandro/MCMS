using BE;
using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class BLL_Permisos
    {
        private DAL_Permisos objDAL = new DAL_Permisos();

        public List<Permisos> ToList(int IDRol)
        {
            return objDAL.ToList(IDRol);
        }

        public int Agregar(Permisos objPer)
        {
            return objDAL.Agregar(objPer);
        }

        public bool Eliminar(Permisos objPer)
        {
            return objDAL.Eliminar(objPer);
        }
    }
}
