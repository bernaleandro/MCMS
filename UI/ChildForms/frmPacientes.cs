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
using UI.ModalForms;
using UI.Utilities;

namespace UI
{
    public partial class frmPacientes : Form
    {
        private static Paciente seleccionado;
        private frmMenu2 bar;
        bool edicion;
        bool eliminar;
        bool read;
        int id;

        public frmPacientes(frmMenu2 direccion, bool read, int id)
        {
            bar = direccion;
            this.read = read;
            this.id = id;

            InitializeComponent();
        }

        private void frmPacientes_Load(object sender, EventArgs e)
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

            if (read)
            {
                pnlPaciente.Width = 1236;
                btnRegistrar.Visible = false;
            }
        }

        private void dgvDatos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            pnlPaciente.Visible = true;

            if (read)
            {
                btnEliminar.Visible = false;
                btnModificar.Visible = false;
            }

            lblPaciente.Text = dgvDatos.CurrentRow.Cells["Apellido"].Value.ToString() + ", " + dgvDatos.CurrentRow.Cells["Nombre"].Value.ToString();
            lblDocumento.Text = dgvDatos.CurrentRow.Cells["Documento"].Value.ToString();
            txbID.Text = dgvDatos.CurrentRow.Cells["IDPaciente"].Value.ToString();

            Paciente objPaciente = new BLL_Paciente().ToList().Where(usu => usu.IDPaciente == Convert.ToInt32(txbID.Text)).FirstOrDefault();

            seleccionado = objPaciente;
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            edicion = false;
            pnlPaciente.Visible = false;

            string direccion = Res.DIRECCION_Pacientes_Reg_;
            bool color = false;

            bar.ModificarDireccion(direccion);
            bar.BarColor(color);

            AbrirDatos(new frmDatosPaciente(seleccionado, edicion, id));
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            edicion = true;
            pnlPaciente.Visible = false;

            string direccion = Res.DIRECCION_Pacientes_Mod_;
            bool color = false;

            bar.ModificarDireccion(direccion);
            bar.BarColor(color);

            AbrirDatos(new frmDatosPaciente(seleccionado, edicion, id));
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            int flag = 2;

            using (var modal = new mdfrmEliminar(flag, id))
            {
                var result = modal.ShowDialog();

                if (result == DialogResult.OK)
                {
                    int idficha = seleccionado.objFicha.IDFicha;

                    Ficha_Medica objficha = new Ficha_Medica()
                    {
                        IDFicha = idficha
                    };

                    Paciente objpaciente = new Paciente()
                    {
                        IDPaciente = Convert.ToInt32(txbID.Text)
                    };

                    eliminar = new BLL_Paciente().EliminarPaciente(objpaciente, objficha);

                    if (eliminar == true)
                    {
                        dgvDatos.Rows.Remove(dgvDatos.CurrentRow);

                        RegistrarBitacora("Eliminar Paciente", 2);

                        pnlPaciente.Visible = false;
                    }
                }
            }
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
            mdfrmInfoPaciente mdfrmInfoPaciente = new mdfrmInfoPaciente(seleccionado.IDPaciente, id);
            mdfrmInfoPaciente.ShowDialog();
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
            pnlDatos.Controls.Add(childForm);
            pnlDatos.Tag = childForm;

            childForm.BringToFront();
            childForm.Show();

            activeForm.FormClosed += ChildForm_FormClosed;
        }

        private void ChildForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            // Accede a los datos ingresados por el usuario después de que el childForm se cierre.
            Paciente paciente = ((frmDatosPaciente)activeForm).DatosPaciente();

            if (paciente != null)
            {
                if (edicion)
                {
                    DataGridViewRow fila = dgvDatos.CurrentRow;
                    fila.Cells["IDPaciente"].Value = paciente.IDPaciente;
                    fila.Cells["Nombre"].Value = paciente.Nombre;
                    fila.Cells["Apellido"].Value = paciente.Apellido;
                    fila.Cells["Documento"].Value = paciente.Documento;
                    fila.Cells["Sexo"].Value = paciente.Sexo;
                    fila.Cells["Email"].Value = paciente.Email;
                    fila.Cells["Telefono"].Value = paciente.Telefono;
                    fila.Cells["Direccion"].Value = paciente.Direccion;
                    fila.Cells["ObraSocial"].Value = paciente.ObraSocial;
                    fila.Cells["IDFicha"].Value = paciente.objFicha.IDFicha;
                }

                else
                {
                    if (paciente.Documento != "")
                    {
                        dgvDatos.Rows.Add(new object[]
                        {
                            paciente.IDPaciente,
                            paciente.Nombre,
                            paciente.Apellido,
                            paciente.Documento,
                            paciente.Sexo,
                            paciente.Email,
                            paciente.Telefono,
                            paciente.Direccion,
                            paciente.ObraSocial,
                            paciente.objFicha.IDFicha,
                        });
                    }
                }

                string direccion = Res.DIRECCION_Pacientes;
                bool color = true;

                bar.ModificarDireccion(direccion);
                bar.BarColor(color);
            }
        }

        private void RegistrarBitacora(string accion, int criticidad)
        {
            Bitacora objBitacora = new Bitacora()
            {
                Accion = accion,
                Modulo = "Pacientes",
                Criticidad = criticidad,
                objUsuario = new Usuario()
                {
                    IDUsuario = id
                }
            };

            int registrado = new BLL_Bitacora().Registrar(objBitacora);
        }

        private void GetText()
        {
            lbl1.Text = Res.Buscar_por;
            lbl2.Text = Res.Nombre;
            lbl3.Text = Res.DGVnoencontrado;
            lbl4.Text = Res.Nombre_del_paciente_;
            lbl5.Text = Res.Documento_;

            btnBusqueda.Text = Res.Buscar;
            btnInformacion.Text = Res.Ver_Informacion;
            btnModificar.Text = Res.Modificar_Paciente;
            btnEliminar.Text = Res.Eliminar_Paciente;
            btnRegistrar.Text = Res.Registrar_Paciente;

            dgvDatos.Columns["Nombre"].HeaderText = Res.Nombre_Persona;
            dgvDatos.Columns["Apellido"].HeaderText = Res.Apellido;
            dgvDatos.Columns["Documento"].HeaderText = Res.Documento;
            dgvDatos.Columns["Email"].HeaderText = Res.Correo_Electronico;
            dgvDatos.Columns["Telefono"].HeaderText = Res.Telefono;
            dgvDatos.Columns["Direccion"].HeaderText = Res.Direccion;
            dgvDatos.Columns["ObraSocial"].HeaderText = Res.Obra_Social;
        }
    }
}
