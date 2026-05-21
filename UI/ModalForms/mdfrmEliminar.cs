using BE;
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
using UI.CultureInfo;

namespace UI.ModalForms
{
    public partial class mdfrmEliminar : Form
    {
        int flag, id;
        public mdfrmEliminar(int f, int id)
        {
            flag = f;
            this.id = id;

            InitializeComponent();
        }

        private void mdfrmEliminar_Load(object sender, EventArgs e)
        {
            Manager manager = new BLL_Manager().ToList().Where(m => m.objUsuario.IDUsuario == id).FirstOrDefault();

            System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(manager.objIdioma.CultureInfo);
            GetText();

            if (flag == 0)
            {
                lblMensaje.Text = Res.ELIMINARusuario;
            }

            else if (flag == 1)
            {
                lblMensaje.Text = Res.ELIMINARprofesional;
            }

            else if (flag == 2)
            {
                lblMensaje.Text = Res.ELIMINARpaciente;
            }

            else if (flag == 3)
            {
                lblMensaje.Text = Res.CANCELARturno;
                icoMensaje.IconChar = FontAwesome.Sharp.IconChar.FileCircleXmark;
                btnEliminar.Text = Res.Si__cancelar;
            }

            else if (flag == 4)
            {
                lblMensaje.Text = Res.ELIMINARturno;
                icoMensaje.IconChar = FontAwesome.Sharp.IconChar.FileCircleMinus;
            }

            else
            {
                lblMensaje.Text = Res.ELIMINARrol;
                lblMensaje.Location = new System.Drawing.Point(239, 22);
                icoMensaje.IconChar = FontAwesome.Sharp.IconChar.DoorClosed;
            }
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void GetText()
        {
            btnEliminar.Text = Res.Si__eliminar;
            btnVolver.Text = Res.No__volver;
        }
    }
}
