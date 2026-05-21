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
    public partial class mdfrmPermisos : Form
    {
        int idrol, id;
        public mdfrmPermisos(int idrol, int id)
        {
            this.idrol = idrol;
            this.id = id;

            InitializeComponent();
        }

        private void mdfrmPermisos_Load(object sender, EventArgs e)
        {
            Manager manager = new BLL_Manager().ToList().Where(m => m.objUsuario.IDUsuario == id).FirstOrDefault();

            System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(manager.objIdioma.CultureInfo);
            GetText();

            List<Permisos> listPermisos = new BLL_Permisos().ToList(idrol);

            foreach (Permisos p in listPermisos)
            {
                dgvPermisos.Rows.Add(new object[]
                {
                    p.objPatentes.NombrePatente,
                    p.SoloLectura == true ? Res.Solo_Lectura : Res.Completo
                });
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void GetText()
        {
            lbl1.Text = Res.Lista_de_patentes;

            btnCerrar.Text = Res.Volver;

            dgvPermisos.Columns["Nombre"].HeaderText = Res.Permiso;
            dgvPermisos.Columns["Lectura"].HeaderText = Res.Acceso;
        }
    }
}
