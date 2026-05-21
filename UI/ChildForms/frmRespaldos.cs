using BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UI.ChildForms
{
    public partial class frmRespaldos : Form
    {
        public frmRespaldos()
        {
            InitializeComponent();
        }

        private void frmRespaldos_Load(object sender, EventArgs e)
        {

        }

        private void btnBrowseBackUp_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Archivos de copia de seguridad (*.bak)|*.bak";
                saveFileDialog.Title = "Seleccionar ubicación para la copia de seguridad";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    txbDireccionBackUp.Text = saveFileDialog.FileName;
                }
            }
        }

        private void btnBrowseRestore_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Archivos de copia de seguridad (*.bak)|*.bak";
                openFileDialog.Title = "Seleccionar archivo de copia de seguridad para restaurar";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    txbDireccionRestore.Text = openFileDialog.FileName;
                }
            }
        }

        private void btnBackUp_Click(object sender, EventArgs e)
        {
            bool guardado = new BLL_Respaldo().BackUp(txbDireccionBackUp.Text);

            if (guardado)
            {
                txbDireccionBackUp.Text = "";
                icoOKBackUp.Visible = true;
            }
        }

        private void btnRestore_Click(object sender, EventArgs e)
        {
            bool guardado = new BLL_Respaldo().Restore(txbDireccionRestore.Text);

            if (guardado)
            {
                txbDireccionRestore.Text = "";
                icoOKRestore.Visible = true;
            }
        }

        private void icoOKBackUp_Click(object sender, EventArgs e)
        {
            icoOKBackUp.Visible = false;
        }

        private void icoOKRestore_Click(object sender, EventArgs e)
        {
            icoOKRestore.Visible = false;
        }
    }
}
