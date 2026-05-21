using BE;
using BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UI.CultureInfo;
using UI.Utilities;

namespace UI.ModalForms
{
    public partial class mdfrmPacientes : Form
    {
        public Paciente propPaciente { get; set; }
        int id;

        public mdfrmPacientes(int id)
        {
            this.id = id;

            InitializeComponent();
        }

        private void mdfrmPacientes_Load(object sender, EventArgs e)
        {
            Manager manager = new BLL_Manager().ToList().Where(m => m.objUsuario.IDUsuario == id).FirstOrDefault();

            System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(manager.objIdioma.CultureInfo);
            GetText();

            List<Paciente> listPaciente = new BLL_Paciente().ToList();

            foreach (Paciente p in listPaciente)
            {
                dgvDatos.Rows.Add(new object[]
                {
                    p.IDPaciente,
                    p.Nombre,
                    p.Apellido,
                    p.Documento,
                    p.Sexo,
                    p.Email,
                    p.Telefono,
                    p.Direccion,
                    p.ObraSocial,
                    p.objFicha.IDFicha,
                });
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

        private void btnSeleccionar_Click(object sender, EventArgs e)
        {
            propPaciente = new Paciente()
            {
                IDPaciente = Convert.ToInt32(dgvDatos.CurrentRow.Cells["IDPaciente"].Value.ToString()),
                Apellido = dgvDatos.CurrentRow.Cells["Apellido"].Value.ToString(),
                Nombre = dgvDatos.CurrentRow.Cells["Nombre"].Value.ToString(),
                Documento = dgvDatos.CurrentRow.Cells["Documento"].Value.ToString(),
                Sexo = dgvDatos.CurrentRow.Cells["Sexo"].Value.ToString(),
                Email = dgvDatos.CurrentRow.Cells["Email"].Value.ToString(),
                Telefono = dgvDatos.CurrentRow.Cells["Telefono"].Value.ToString(),
                Direccion = dgvDatos.CurrentRow.Cells["Direccion"].Value.ToString(),
                ObraSocial = dgvDatos.CurrentRow.Cells["ObraSocial"].Value.ToString(),
            };

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnBusqueda_Click(object sender, EventArgs e)
        {
            string filtro = ((OpcionCombo)cmbBusqueda.SelectedItem).Valor.ToString();

            int cont = 0;

            if (dgvDatos.Rows.Count > 0)
            {
                foreach (DataGridViewRow row in dgvDatos.Rows)
                {
                    if (row.Cells[filtro].Value.ToString().Trim().ToUpper().Contains(txbBusqueda.Text.Trim().ToUpper()))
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
        }

        private void GetText()
        {
            lbl1.Text = Res.Lista_de_Pacientes;
            lbl2.Text = Res.Buscar_por;
            lbl3.Text = Res.Nombre;
            lbl4.Text = Res.DGVnoencontrado;

            btnBusqueda.Text = Res.Buscar;
            btnSeleccionar.Text = Res.Seleccionar_Paciente;

            dgvDatos.Columns["Nombre"].HeaderText = Res.Nombre_Persona;
            dgvDatos.Columns["Apellido"].HeaderText = Res.Apellido;
            dgvDatos.Columns["Direccion"].HeaderText = Res.Direccion;
            dgvDatos.Columns["ObraSocial"].HeaderText = Res.Obra_Social;
        }
    }
}
