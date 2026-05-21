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
    public partial class mdfrmInfoProfesional : Form
    {
        int id, idmanager;
        public mdfrmInfoProfesional(int id, int idmanager)
        {
            this.id = id;
            this.idmanager = idmanager;

            InitializeComponent();   
        }

        private void mdfrmInfoProfesional_Load(object sender, EventArgs e)
        {
            Manager manager = new BLL_Manager().ToList().Where(m => m.objUsuario.IDUsuario == idmanager).FirstOrDefault();

            System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(manager.objIdioma.CultureInfo);
            GetText();

            Profesional profesional = new BLL_Profesional().ToList().Where(u => u.IDProfesional == id).FirstOrDefault();

            lblApellido.Text = profesional.objUsuario.Apellido;
            lblNombre.Text = profesional.objUsuario.Nombre;
            lblDocumento.Text = profesional.objUsuario.Documento;
            lblSexo.Text = profesional.objUsuario.Sexo;
            lblEmail.Text = profesional.objUsuario.Email;
            lblTelefono.Text = profesional.objUsuario.Telefono;
            lblID.Text = profesional.IDProfesional.ToString();
            lblMatricula.Text = profesional.Matricula;
            lblConsultorio.Text = profesional.Consultorio;
            lblEspecialidad.Text = profesional.Especialidad;
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void GetText()
        {
            lbl1.Text = Res.Informacion_del_Profesional;
            lbl2.Text = Res.Apellido_;
            lbl3.Text = Res.Nombre_;
            lbl4.Text = Res.Documento_;
            lbl5.Text = Res.Sexo_;
            lbl6.Text = Res.Correo_Electronico_;
            lbl7.Text = Res.ID_de_Profesional_;
            lbl8.Text = Res.Numero_de_Matricula_;
            lbl9.Text = Res.Consultorio_;
            lbl10.Text = Res.Especialidad_empeñada_;

            btnVolver.Text = Res.Volver;
        }
    }
}
