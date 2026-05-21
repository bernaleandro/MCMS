using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class DAL_Respaldo
    {
        public bool BackUp(string backupFilePath)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(DBMCMS.sqlstring))
                {
                    connection.Open();

                    // Comando SQL para realizar el backup
                    string backupCommand = $"BACKUP DATABASE {connection.Database} TO DISK = '{backupFilePath}'";


                    using (SqlCommand cmd = new SqlCommand(backupCommand, connection))
                    {
                        cmd.ExecuteNonQuery();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool Restore(string backupFilePath)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(DBMCMS.sqlstring))
                {
                    connection.Open();

                    // Comando SQL para realizar la restauración
                    string restoreCommand = $"USE master RESTORE DATABASE {connection.Database} FROM DISK = '{backupFilePath}' WITH REPLACE";

                    using (SqlCommand cmd = new SqlCommand(restoreCommand, connection))
                    {
                        cmd.ExecuteNonQuery();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }
}
