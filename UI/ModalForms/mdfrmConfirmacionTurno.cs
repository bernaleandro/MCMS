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
    public partial class mdfrmConfirmacionTurno : Form
    {
        public Turno turno;
        string prof, pac;
        int id;
        public mdfrmConfirmacionTurno(Turno objTurno, string profesional, string paciente, int id)
        {
            turno = objTurno;
            prof = profesional;
            pac = paciente;
            this.id = id;

            InitializeComponent();
        }

        private void mdfrmConfirmacionTurno_Load(object sender, EventArgs e)
        {
            Manager manager = new BLL_Manager().ToList().Where(m => m.objUsuario.IDUsuario == id).FirstOrDefault();

            System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(manager.objIdioma.CultureInfo);
            GetText();

            lblEspecialidad.Text = turno.objProfesional.Especialidad;
            lblPaciente.Text = pac;
            lblProfesional.Text = prof;
            lblMotivo.Text = turno.Motivo;
            lblFecha.Text = turno.Fecha.ToString("D");
            lblHora.Text = turno.Fecha.ToString("t");
            
            if(turno.Precio == 0)
            {
                lblValor.Text = Res.Por_obra_social + " (" + turno.objPaciente.ObraSocial + ")";
            }

            else
            {
                lblValor.Text = "$ " + turno.Precio + " " + Res.de_forma_particular;
            }
        }

        private void btnSi_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnNo_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public void GetText()
        {
            lbl1.Text = Res.Confirmacion_de_turno;
            lbl2.Text = Res.Para_;
            lbl3.Text = Res.Para_el_paciente_;
            lbl4.Text = Res.Con_el_profesional_;
            lbl5.Text = Res.Por_un_a_;
            lbl6.Text = Res.Pagando_;
            lbl7.Text = Res.El_dia_;
            lbl8.Text = Res.A_las_;

            btnNo.Text = Res.Cancelar;
            btnSi.Text = Res.Confirmar;
        }
    }
}
