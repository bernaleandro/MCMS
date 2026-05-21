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
    public partial class mdfrmInfoUsuario : Form
    {
        int id, idmanager;
        public mdfrmInfoUsuario(int seleccionado, int idmanager)
        {
            id = seleccionado;
            this.idmanager = idmanager;

            InitializeComponent();
        }

        private void mdfrmInfoUsuario_Load(object sender, EventArgs e)
        {
            Manager manager = new BLL_Manager().ToList().Where(m => m.objUsuario.IDUsuario == idmanager).FirstOrDefault();

            System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(manager.objIdioma.CultureInfo);
            GetText();

            Usuario usuario = new BLL_Usuario().ToList().Where(u => u.IDUsuario == id).FirstOrDefault();

            lblApellido.Text = usuario.Apellido;
            lblNombre.Text = usuario.Nombre;
            lblDocumento.Text = usuario.Documento;
            lblSexo.Text = usuario.Sexo;
            lblEmail.Text = usuario.Email;
            lblTelefono.Text = usuario.Telefono;
            lblID.Text = usuario.IDUsuario.ToString();
            lblRol.Text = usuario.objRol.Descripcion;
            lblEstado.Text = usuario.Estado == true ? "Bloqueado" : "Desbloqueado";
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void GetText()
        {
            lbl1.Text = Res.Informacion_del_Usuario;
            lbl2.Text = Res.Apellido_;
            lbl3.Text = Res.Nombre_;
            lbl4.Text = Res.Documento_;
            lbl5.Text = Res.Sexo_;
            lbl6.Text = Res.Correo_Electronico_;
            lbl7.Text = Res.Numero_de_Telefono_;
            lbl8.Text = Res.ID_de_Usuario_;
            lbl9.Text = Res.Rol_en_el_sistema_;
            lbl10.Text = Res.Estado_actual_en_el_sistema_;

            btnVolver.Text = Res.Volver;
        }
    }
}
