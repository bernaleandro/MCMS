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
using UI.Utilities;

namespace UI.ModalForms
{
    public partial class mdfrmTurnos : Form
    {
        private static Usuario profesional;
        public Turno propTurno { get; set; }
        int id;

        public mdfrmTurnos(Usuario logueado, int id)
        {
            profesional = logueado;
            this.id = id;

            InitializeComponent();
        }

        private void mdfrmTurnos_Load(object sender, EventArgs e)
        {
            Manager manager = new BLL_Manager().ToList().Where(m => m.objUsuario.IDUsuario == id).FirstOrDefault();

            System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(manager.objIdioma.CultureInfo);
            GetText();

            List<Turno> listturno = new BLL_Turno().ToList();

            foreach (Turno t in listturno)
            {
                dgvDatos.Rows.Add(new object[]
                {
                    t.IDTurno,
                    t.objProfesional.objUsuario.IDUsuario,
                    t.objProfesional.IDProfesional,
                    t.objPaciente.IDPaciente,
                    t.Fecha,
                    t.objPaciente.Apellido,
                    t.objPaciente.Nombre,
                    t.Motivo, 
                    t.Estado
                });
            }

            int cont = 0;

            if (dgvDatos.Rows.Count > 0)
            {
                foreach (DataGridViewRow row in dgvDatos.Rows)
                {
                    if (row.Cells["IDUsuario"].Value.ToString().Trim().ToUpper().Contains(profesional.IDUsuario.ToString().Trim().ToUpper()) 
                        && (row.Cells["Estado"].Value.ToString().Trim().ToUpper().Contains("Esperar".Trim().ToUpper())
                        || row.Cells["Estado"].Value.ToString().Trim().ToUpper().Contains("Confirmado".Trim().ToUpper())))
                    {
                        row.Visible = true;
                    }

                    else
                    {
                        row.Visible = false;

                        cont += 1;
                    }
                }
            }

            if (dgvDatos.Rows.Count == cont)
            {
                pnlError.Visible = true;
            }

            else
            {
                pnlError.Visible = false;
            }

            foreach (DataGridViewColumn column in dgvDatos.Columns)
            {
                if (column.Visible)
                {
                    cmbBusqueda.Items.Add(new OpcionCombo()
                    {
                        Valor = column.Name,
                        Texto = column.HeaderText
                    });
                }
            }

            cmbBusqueda.DisplayMember = "Texto";
            cmbBusqueda.ValueMember = "Valor";
            cmbBusqueda.SelectedIndex = 0;
        }

        private void dgvDatos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            btnSeleccionar.Enabled = true;
        }

        private void btnSeleccionar_Click(object sender, EventArgs e)
        {
            propTurno = new Turno()
            {
                IDTurno = Convert.ToInt32(dgvDatos.CurrentRow.Cells["IDTurno"].Value.ToString()),
                Fecha = Convert.ToDateTime(dgvDatos.CurrentRow.Cells["Fecha"].Value.ToString()),
                objPaciente = new Paciente()
                {
                    IDPaciente = Convert.ToInt32(dgvDatos.CurrentRow.Cells["IDPaciente"].Value.ToString()),
                    Nombre = dgvDatos.CurrentRow.Cells["Nombre"].Value.ToString(),
                    Apellido = dgvDatos.CurrentRow.Cells["Apellido"].Value.ToString(),
                },
                objProfesional = new Profesional()
                {
                    IDProfesional = Convert.ToInt32(dgvDatos.CurrentRow.Cells["IDProfesional"].Value.ToString())
                },
                Motivo = dgvDatos.CurrentRow.Cells["Motivo"].Value.ToString()
            };

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void GetText()
        {
            lbl1.Text = Res.Turnos_de_Hoy;
            lbl2.Text = Res.Buscar_por;
            lbl3.Text = Res.Nombre;
            lbl4.Text = Res.DGVnoencontrado;

            btnBusqueda.Text = Res.Buscar;
            btnVolver.Text = Res.Volver;
            btnSeleccionar.Text = Res.Seleccionar_Profesional;

            dgvDatos.Columns["Fecha"].HeaderText = Res.Fecha_Hora;
            dgvDatos.Columns["Nombre"].HeaderText = Res.Nombre;
            dgvDatos.Columns["Apellido"].HeaderText = Res.Apellido;
            dgvDatos.Columns["Estado"].HeaderText = Res.Estado;
        }
    }
}
