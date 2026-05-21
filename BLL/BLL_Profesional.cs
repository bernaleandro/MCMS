using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BE;
using DAL;

namespace BLL
{
    public class BLL_Profesional
    {
        private DAL_Profesional objDAL = new DAL_Profesional();

        public List<Profesional> ToList()
        {
            return objDAL.ToList(); // RETORNAR la lista que contiene los atributos de la clase Profesional de la DAL.
        }

        public int RegistrarProfesional(Profesional objPro)
        {
            return objDAL.RegistrarProfesional(objPro);
        }

        public bool ModificarProfesional(Profesional objPro)
        {
            return objDAL.ModificarProfesional(objPro);
        }

        public bool EliminarProfesional(Profesional objPro)
        {
            return objDAL.EliminarProfesional(objPro);
        }
    }
}
