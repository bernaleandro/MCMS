using BE;
using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class BLL_Rol
    {
        private DAL_Rol objDAL = new DAL_Rol();

        public List<Rol> ToList()
        {
            return objDAL.ToList(); // RETORNAR la lista que contiene los atributos de la clase Rol de la DAL.
        }

        public int Crear(Rol objRol)
        {
            return objDAL.Crear(objRol);
        }

        public bool Eliminar(int IDRol)
        {
            return objDAL.Eliminar(IDRol);
        }
    }
}
