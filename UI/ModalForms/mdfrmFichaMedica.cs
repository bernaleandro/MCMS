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

namespace UI
{
    public partial class mdfrmFichaMedica : Form
    {
        string nombrepaciente;
        int idpaciente, id;

        public mdfrmFichaMedica(int idpaciente, string nombre, int id)
        {
            this.idpaciente = idpaciente;
            this.id = id;
            nombrepaciente = nombre;

            InitializeComponent();
        }

        private void frmFichaMedica_Load(object sender, EventArgs e)
        {
            Manager manager = new BLL_Manager().ToList().Where(m => m.objUsuario.IDUsuario == id).FirstOrDefault();

            System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(manager.objIdioma.CultureInfo);
            GetText();

            lblPaciente.Text = nombrepaciente;

            Paciente paciente = new BLL_Paciente().ToList().Where(p => p.IDPaciente == idpaciente).FirstOrDefault();

            lblAltura.Text = paciente.objFicha.Altura.ToString() + " m";
            lblPeso.Text = paciente.objFicha.Peso.ToString() + " kg";
            lblSangre.Text = paciente.objFicha.TipoSangre;

            List<Observaciones> listobservaciones = new BLL_Observaciones().ToList(paciente.objFicha.IDFicha);

            foreach (Observaciones o in listobservaciones)
            {
                dgvDatos.Rows.Add(new object[]
                {
                        o.IDObservaciones,
                        o.Tipo,
                        o.Nombre,
                        o.objFicha.IDFicha
                });
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void GetText()
        {
            lbl1.Text = Res.Ficha_Medica;
            lbl2.Text = Res.Paciente_;
            lbl3.Text = Res.Altura_;
            lbl4.Text = Res.Peso_;
            lbl5.Text = Res.Tipo_de_Sangre_;
            lbl6.Text = Res.Observaciones;

            btnCerrar.Text = Res.Volver;

            dgvDatos.Columns["Tipo"].HeaderText = Res.Tipo;
            dgvDatos.Columns["Nombre"].HeaderText = Res.Nombre;
        }
    }
}
