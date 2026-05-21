using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class BLL_Respaldo
    {
        private DAL_Respaldo objDAL = new DAL_Respaldo();

        public bool BackUp(string backupFilePath)
        {
            return objDAL.BackUp(backupFilePath);
        }

        public bool Restore(string backupFilePath)
        {
            return objDAL.Restore(backupFilePath);
        }
    }
}
