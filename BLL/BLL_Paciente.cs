using BE;
using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class BLL_Paciente
    {
        private DAL_Paciente objDAL = new DAL_Paciente();

        public List<Paciente> ToList()
        {
            return objDAL.ToList();
        }

        public int RegistrarPaciente(Paciente objPac, Ficha_Medica objFM)
        {
            return objDAL.RegistrarPaciente(objPac, objFM);
        }

        public bool ModificarPaciente(Paciente objPac, Ficha_Medica objFM)
        {
            return objDAL.ModificarPaciente(objPac, objFM);
        }

        public bool EliminarPaciente(Paciente objPac, Ficha_Medica objFM)
        {
            return objDAL.EliminarPaciente(objPac, objFM);
        }
    }
}
