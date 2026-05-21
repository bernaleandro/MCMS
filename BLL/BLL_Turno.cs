using BE;
using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class BLL_Turno
    {
        private DAL_Turno objDAL = new DAL_Turno();

        public List<Turno> ToList()
        {
            return objDAL.ToList(); // RETORNAR la lista que contiene los atributos de la clase Turno de la DAL.
        }

        public int Crear(Turno objTur)
        {
            return objDAL.Crear(objTur);
        }

        public bool ModificarEstado(Turno objTur)
        {
            return objDAL.ModificarEstado(objTur);
        }

        public bool Eliminar(Turno objTur)
        {
            return objDAL.Eliminar(objTur);
        }
    }
}
