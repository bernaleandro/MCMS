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
    public partial class mdfrmInfoTurno : Form
    {
        int id, idpaciente, idprofesional, idmanager;

        public mdfrmInfoTurno(int id, int idmanager)
        {
            this.id = id;
            this.idmanager = idmanager;

            InitializeComponent();
        }

        private void mdfrmInfoTurno_Load(object sender, EventArgs e)
        {
            Manager manager = new BLL_Manager().ToList().Where(m => m.objUsuario.IDUsuario == idmanager).FirstOrDefault();

            System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(manager.objIdioma.CultureInfo);
            GetText();

            Turno turno = new BLL_Turno().ToList().Where(t => t.IDTurno == id).FirstOrDefault();

            lblPaciente.Text = turno.objPaciente.Apellido + ", " + turno.objPaciente.Nombre;
            lblProfesional.Text = turno.objProfesional.objUsuario.Apellido + ", " + turno.objProfesional.objUsuario.Nombre;
            lblFecha.Text = turno.Fecha.ToString("g");
            lblAtencion.Text = turno.Atencion;
            lblMotivo.Text = turno.Motivo;
            lblID.Text = turno.IDTurno.ToString();
            lblEstado.Text = turno.Estado;
            lblEspecialidad.Text = turno.objProfesional.Especialidad;
            lblConsultorio.Text = turno.objProfesional.Consultorio;

            if (turno.Precio == 0)
            {
                lblValor.Text = "Por obra social (" + turno.objPaciente.ObraSocial + ")";
            }

            else
            {
                lblValor.Text = "$ " + turno.Precio + " de forma particular";
            }

            idpaciente = turno.objPaciente.IDPaciente;
            idprofesional = turno.objProfesional.IDProfesional;

            if(lblEstado.Text == "Cancelado")
            {
                lblEstado.ForeColor = Color.Firebrick;
            }
        }

        private void btnPaciente_Click(object sender, EventArgs e)
        {
            mdfrmInfoPaciente mdfrmInfoPaciente = new mdfrmInfoPaciente(idpaciente, idmanager);
            mdfrmInfoPaciente.ShowDialog();
        }

        private void btnProfesional_Click(object sender, EventArgs e)
        {
            mdfrmInfoProfesional mdfrmInfoProfesional = new mdfrmInfoProfesional(idprofesional, idmanager);
            mdfrmInfoProfesional.ShowDialog();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void GetText()
        {
            lbl1.Text = Res.Informacion_del_Turno;
            lbl2.Text = Res.Paciente_;
            lbl3.Text = Res.Profesional_;
            lbl4.Text = Res.Fecha_y_Hora_;
            lbl5.Text = Res.Atencion_por_;
            lbl6.Text = Res.Pago_;
            lbl7.Text = Res.Motivo_;
            lbl8.Text = Res.ID_de_Turno_;
            lbl9.Text = Res.Especialidad_;
            lbl10.Text = Res.Consultorio_;
            lbl10.Text = Res.Estado_;

            btnPaciente.Text = Res.Ver_Paciente;
            btnProfesional.Text = Res.Ver_Profesional;
            btnVolver.Text = Res.Volver;
        }
    }
}
