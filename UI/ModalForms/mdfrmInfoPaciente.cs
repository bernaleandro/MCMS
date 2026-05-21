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
    public partial class mdfrmInfoPaciente : Form
    {
        int id, idmanager;

        public mdfrmInfoPaciente(int id, int manager)
        {
            InitializeComponent();

            this.id = id;
            idmanager = manager;
        }

        private void mdfrmInfoPaciente_Load(object sender, EventArgs e)
        {
            Manager manager = new BLL_Manager().ToList().Where(m => m.objUsuario.IDUsuario == idmanager).FirstOrDefault();

            System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(manager.objIdioma.CultureInfo);
            GetText();

            Paciente paciente = new BLL_Paciente().ToList().Where(u => u.IDPaciente == id).FirstOrDefault();

            lblApellido.Text = paciente.Apellido;
            lblNombre.Text = paciente.Nombre;
            lblDocumento.Text = paciente.Documento;
            lblSexo.Text = paciente.Sexo;
            lblEmail.Text = paciente.Email;
            lblTelefono.Text = paciente.Telefono;
            lblDireccion.Text = paciente.Direccion;
            lblID.Text = paciente.IDPaciente.ToString();
            lblObraSocial.Text = paciente.ObraSocial;
        }

        private void btnFichaMedica_Click(object sender, EventArgs e)
        {
            int idpaciente = Convert.ToInt32(lblID.Text);
            string nombrepaciente = lblApellido.Text + ", " + lblNombre.Text;

            mdfrmFichaMedica frmFichaMedica = new mdfrmFichaMedica(idpaciente, nombrepaciente, idmanager);
            frmFichaMedica.ShowDialog();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void GetText()
        {
            lbl1.Text = Res.Informacion_del_Paciente;
            lbl2.Text = Res.Apellido_;
            lbl3.Text = Res.Nombre_;
            lbl4.Text = Res.Documento_;
            lbl5.Text = Res.Sexo_;
            lbl6.Text = Res.Correo_Electronico_;
            lbl7.Text = Res.Numero_de_Telefono_;
            lbl8.Text = Res.Direccion_;
            lbl9.Text = Res.ID_del_Paciente_;
            lbl10.Text = Res.Obra_Social_;

            btnVisitas.Text = Res.Ver_Visitas;
            btnFichaMedica.Text = Res.Ver_Ficha_Medica;
            btnVolver.Text = Res.Volver;
        }
    }
}
