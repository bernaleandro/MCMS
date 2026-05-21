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
using UI.ModalForms;
using UI.Utilities;

namespace UI
{
    public partial class frmProfesionales : Form
    {
        private static Profesional seleccionado;
        private frmMenu2 bar;
        bool read;
        int id;

        public frmProfesionales(frmMenu2 direccion, bool read, int id)
        {
            bar = direccion;
            this.read = read;
            this.id = id;

            InitializeComponent();
        }

        private void frmProfesionales_Load(object sender, EventArgs e)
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
                    p.Matricula,
                    p.Especialidad,
                    p.Consultorio,
                    p.objUsuario.Nombre,
                    p.objUsuario.Apellido,
                    p.objUsuario.Documento,
                    p.objUsuario.Sexo,
                    p.objUsuario.Email,
                    p.objUsuario.Telefono,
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

        private void dgvDatos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            pnlProfesional.Visible = true;

            if (read)
            {
                btnModificar.Visible = false;
            }

            lblProfesional.Text = dgvDatos.CurrentRow.Cells["Apellido"].Value.ToString() + ", " + dgvDatos.CurrentRow.Cells["Nombre"].Value.ToString();
            lblDocumento.Text = dgvDatos.CurrentRow.Cells["Documento"].Value.ToString();
            txbID.Text = dgvDatos.CurrentRow.Cells["IDProfesional"].Value.ToString();

            Profesional objProfesional = new BLL_Profesional().ToList().Where(usu => usu.IDProfesional == Convert.ToInt32(txbID.Text)).FirstOrDefault();

            seleccionado = objProfesional;
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            string direccion = Res.DIRECCION_Pacientes_Mod_;
            bool color = false;

            bar.ModificarDireccion(direccion);
            bar.BarColor(color);

            pnlProfesional.Visible = false;

            AbrirDatos(new frmDatosProfesional(seleccionado, id));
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

        private void btnInformacion_Click(object sender, EventArgs e)
        {
            mdfrmInfoProfesional mdfrmInfoProfesional = new mdfrmInfoProfesional(seleccionado.IDProfesional, id);
            mdfrmInfoProfesional.ShowDialog();
        }

        private static Form activeForm = null;

        private void AbrirDatos(Form childForm) // Este evento se encarga de ABRIR el formulario de los Button mas pequeño en un panel.
        {
            if (activeForm != null)
            {
                activeForm.Close();
            }

            activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            pnlDatosProfesional.Controls.Add(childForm);
            pnlDatosProfesional.Tag = childForm;

            childForm.BringToFront();
            childForm.Show();

            activeForm.FormClosed += ChildForm_FormClosed;
        }
        private void ChildForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            // Accede a los datos ingresados por el usuario después de que el childForm se cierre.
            Profesional profesional = ((frmDatosProfesional)activeForm).DatosProfesional();

            DataGridViewRow fila = dgvDatos.CurrentRow;
            fila.Cells["Matricula"].Value = profesional.Matricula;
            fila.Cells["Especialidad"].Value = profesional.Especialidad;
            fila.Cells["Consultorio"].Value = profesional.Consultorio;

            string direccion = "/   Profesionales";
            bool color = true;

            bar.ModificarDireccion(direccion);
            bar.BarColor(color);
        }

        private void GetText()
        {
            lbl1.Text = Res.Buscar_por;
            lbl2.Text = Res.Nombre;
            lbl3.Text = Res.DGVnoencontrado;
            lbl4.Text = Res.Nombre_del_profesional_;
            lbl5.Text = Res.Documento_;
            lbl6.Text = Res.PROFatencion;

            btnBusqueda.Text = Res.Buscar;
            btnInformacion.Text = Res.Ver_Informacion;
            btnModificar.Text = Res.Modificar_Profesional;

            dgvDatos.Columns["Matricula"].HeaderText = Res.Matricula;
            dgvDatos.Columns["Especialidad"].HeaderText = Res.Especialidad;
            dgvDatos.Columns["Nombre"].HeaderText = Res.Nombre_Persona;
            dgvDatos.Columns["Apellido"].HeaderText = Res.Apellido;
            dgvDatos.Columns["Documento"].HeaderText = Res.Documento;
            dgvDatos.Columns["Telefono"].HeaderText = Res.Telefono;
        }
    }
}
