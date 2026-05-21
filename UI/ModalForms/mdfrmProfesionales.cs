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
    public partial class mdfrmProfesionales : Form
    {
        public Profesional propProf { get; set; }
        int id;

        public mdfrmProfesionales(int id)
        {
            this.id = id;

            InitializeComponent();
        }

        private void mdfrmProfesionales_Load(object sender, EventArgs e)
        {
            Manager manager = new BLL_Manager().ToList().Where(m => m.objUsuario.IDUsuario == id).FirstOrDefault();

            System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(manager.objIdioma.CultureInfo);
            GetText();

            List<Profesional> listProfesional = new BLL_Profesional().ToList();

            foreach (Profesional p in listProfesional)
            {
                dgvDatos.Rows.Add(new object[]
                {
                    p.IDProfesional,
                    p.Especialidad,
                    p.Consultorio,
                    p.objUsuario.Nombre,
                    p.objUsuario.Apellido,
                    p.objUsuario.Documento,
                    p.objUsuario.Sexo,
                    p.objUsuario.Email,
                    p.objUsuario.Telefono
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
            propProf = new Profesional()
            {
                IDProfesional = Convert.ToInt32(dgvDatos.CurrentRow.Cells["IDProfesional"].Value.ToString()),
                Especialidad = dgvDatos.CurrentRow.Cells["Especialidad"].Value.ToString(),
                Consultorio = dgvDatos.CurrentRow.Cells["Consultorio"].Value.ToString(),
                objUsuario = new Usuario()
                {
                    Apellido = dgvDatos.CurrentRow.Cells["Apellido"].Value.ToString(),
                    Nombre = dgvDatos.CurrentRow.Cells["Nombre"].Value.ToString(),
                    Documento = dgvDatos.CurrentRow.Cells["Documento"].Value.ToString(),
                    Sexo = dgvDatos.CurrentRow.Cells["Sexo"].Value.ToString(),
                    Email = dgvDatos.CurrentRow.Cells["Email"].Value.ToString(),
                    Telefono = dgvDatos.CurrentRow.Cells["Telefono"].Value.ToString()
                }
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
            lbl1.Text = Res.Lista_de_profesionales;
            lbl2.Text = Res.Buscar_por;
            lbl3.Text = Res.Nombre;
            lbl4.Text = Res.DGVnoencontrado;

            btnBusqueda.Text = Res.Buscar;
            btnSeleccionar.Text = Res.Seleccionar_Profesional;

            dgvDatos.Columns["Especialidad"].HeaderText = Res.Especialidad;
            dgvDatos.Columns["Nombre"].HeaderText = Res.Nombre;
            dgvDatos.Columns["Apellido"].HeaderText = Res.Apellido;
        }
    }
}
