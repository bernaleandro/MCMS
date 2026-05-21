using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Web.Security;
using System.Windows.Forms;
using BE;
using BLL;
using Guna.UI2.AnimatorNS;
using UI.CultureInfo;
using UI.ModalForms;
using UI.Utilities;

namespace UI
{
    public partial class frmUsuarios : Form
    {
        private static Usuario logueado, seleccionado;
        private frmMenu2 bar;
        bool edicion, read;

        public frmUsuarios(frmMenu2 direccion, Usuario ingreso, bool read)
        {
            bar = direccion;
            logueado = ingreso;
            this.read = read;

            InitializeComponent();
        }

        private void frmUsuarios_Load(object sender, EventArgs e)
        {
            Manager manager = new BLL_Manager().ToList().Where(m => m.objUsuario.IDUsuario == logueado.IDUsuario).FirstOrDefault();

            System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(manager.objIdioma.CultureInfo);
            GetText();

            List<Usuario> listUsuario = new BLL_Usuario().ToList();

            foreach(Usuario u in listUsuario)
            {
                dgvDatos.Rows.Add(new object[]
                {
                    u.IDUsuario,
                    u.Nombre,
                    u.Apellido,
                    u.Documento,
                    u.Sexo,
                    u.Email,
                    u.Clave,
                    u.objRol.IDRol,
                    u.objRol.Descripcion,
                    u.IntentosFallidos,
                    u.Estado == true ? Res.Bloqueado : Res.Desbloqueado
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
                pnlUsuario.Width = 1236;
                btnCrearUsuario.Visible = false;
            }
        }

        private void dgvDatos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            pnlUsuario.Visible = true;

            if (read)
            {
                btnEliminar.Visible = false;
                btnModificar.Visible = false;
            }

            lblUsuario.Text = dgvDatos.CurrentRow.Cells["Apellido"].Value.ToString() + ", " + dgvDatos.CurrentRow.Cells["Nombre"].Value.ToString();
            lblDocumento.Text = dgvDatos.CurrentRow.Cells["Documento"].Value.ToString();
            txbID.Text = dgvDatos.CurrentRow.Cells["IDUsuario"].Value.ToString();
            string estado = dgvDatos.CurrentRow.Cells["Estado"].Value.ToString();

            if (estado == Res.Desbloqueado)
            {
                icoEstado.IconChar = FontAwesome.Sharp.IconChar.LockOpen;
                icoEstado.IconColor = Color.PaleGreen;
            }

            else
            {
                icoEstado.IconChar = FontAwesome.Sharp.IconChar.Lock;
                icoEstado.IconColor = Color.Firebrick;
            }

            Usuario objUsuario = new BLL_Usuario().ToList().Where(usu => usu.IDUsuario == Convert.ToInt32(txbID.Text)).FirstOrDefault();

            seleccionado = objUsuario;
        }

        bool inicio = false;

        private void btnCrearUsuario_Click(object sender, EventArgs e)
        {
            edicion = false;
            pnlUsuario.Visible = false;

            string direccion = Res.DIRECCION_Usuarios_Crear;
            bool color = false;

            bar.ModificarDireccion(direccion);
            bar.BarColor(color);

            AbrirDatos(new frmDatosUsuario(seleccionado, edicion, inicio, logueado.IDUsuario));
        }

        private void btnModificarUsuario_Click(object sender, EventArgs e)
        {
            try
            {
                if (pnlUsuario.Visible == true)
                {
                    if (logueado.IDUsuario == seleccionado.IDUsuario)
                    {
                        inicio = true;
                    }

                    edicion = true;
                    pnlUsuario.Visible = false;

                    string direccion = Res.DIRECCION_Usuarios_Mod_;
                    bool color = false;

                    bar.ModificarDireccion(direccion);
                    bar.BarColor(color);

                    AbrirDatos(new frmDatosUsuario(seleccionado, edicion, inicio, logueado.IDUsuario));
                }
            }

            catch(Exception ex)
            {
                mdfrmError mdfrmError = new mdfrmError(ex);

                mdfrmError.ShowDialog();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            int flag = 0;

            using (var modal = new mdfrmEliminar(flag, logueado.IDUsuario))
            {
                var result = modal.ShowDialog();

                if (result == DialogResult.OK)
                {
                    string Mensaje = string.Empty;
                    bool eliminar;

                    if (seleccionado.Profesional)
                    {
                        Profesional objprofesional = new Profesional()
                        {
                            objUsuario = new Usuario
                            {
                                IDUsuario = Convert.ToInt32(txbID.Text)
                            }
                        };

                        eliminar = new BLL_Profesional().EliminarProfesional(objprofesional);

                        if (eliminar)
                        {
                            RegistrarBitacora("Eliminar Profesional", 3);
                        }
                    }

                    Usuario objusuario = new Usuario()
                    {
                        IDUsuario = Convert.ToInt32(txbID.Text)
                    };

                    eliminar = new BLL_Usuario().EliminarUsuario(objusuario);

                    if (eliminar)
                    {
                        RegistrarBitacora("Eliminar Usuario", 3);

                        dgvDatos.Rows.Remove(dgvDatos.CurrentRow);
                        pnlUsuario.Visible = false;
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

            if(dgvDatos.Rows.Count == cont)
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
            mdfrmInfoUsuario mdfrmInfoUsuario = new mdfrmInfoUsuario(seleccionado.IDUsuario, logueado.IDUsuario);
            mdfrmInfoUsuario.ShowDialog();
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
            pnlDatosUsuario.Controls.Add(childForm);
            pnlDatosUsuario.Tag = childForm;

            childForm.BringToFront();
            childForm.Show();

            activeForm.FormClosed += ChildForm_FormClosed;
        }

        private void ChildForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            // Accede a los datos ingresados por el usuario después de que el childForm se cierre.
            Usuario usuario = ((frmDatosUsuario)activeForm).DatosUsuario();

            if (usuario != null)
            {
                // MAL
                string descripcion = null;

                if (usuario.objRol.IDRol == 1)
                {
                    descripcion = "Personal Administrativo";
                }

                else if (usuario.objRol.IDRol == 2)
                {
                    descripcion = "Profesional";
                }

                else
                {
                    descripcion = "Personal Superior";
                }

                if (edicion)
                {
                    DataGridViewRow fila = dgvDatos.CurrentRow;
                    fila.Cells["IDUsuario"].Value = usuario.IDUsuario;
                    fila.Cells["Nombre"].Value = usuario.Nombre;
                    fila.Cells["Apellido"].Value = usuario.Apellido;
                    fila.Cells["Documento"].Value = usuario.Documento;
                    fila.Cells["Sexo"].Value = usuario.Sexo;
                    fila.Cells["Email"].Value = usuario.Email;
                    fila.Cells["Clave"].Value = usuario.Clave;
                    fila.Cells["IDRol"].Value = usuario.objRol.IDRol;
                    fila.Cells["Descripcion"].Value = descripcion;
                    fila.Cells["Estado"].Value = usuario.Estado == true ? Res.Bloqueado : Res.Desbloqueado;
                }

                else
                {
                    if (usuario.Documento != "")
                    {
                        dgvDatos.Rows.Add(new object[]
                        {
                            usuario.IDUsuario,
                            usuario.Nombre,
                            usuario.Apellido,
                            usuario.Documento,
                            usuario.Sexo,
                            usuario.Email,
                            usuario.Clave,
                            usuario.objRol.IDRol,
                            descripcion,
                            usuario.IntentosFallidos,
                            usuario.Estado == true ? Res.Bloqueado : Res.Desbloqueado
                        });

                    }                  
                }

                string direccion = Res.DIRECCION_Usuarios;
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
                Modulo = "Usuarios",
                Criticidad = criticidad,
                objUsuario = new Usuario()
                {
                    IDUsuario = logueado.IDUsuario
                }
            };

            int registrado = new BLL_Bitacora().Registrar(objBitacora);
        }

        private void GetText()
        {
            lbl1.Text = Res.Buscar_por;
            lbl2.Text = Res.Nombre;
            lbl3.Text = Res.DGVnoencontrado;
            lbl4.Text = Res.Nombre_de_usuario_;
            lbl5.Text = Res.Documento_;

            btnBusqueda.Text = Res.Buscar;
            btnInformacion.Text = Res.Ver_Informacion;
            btnModificar.Text = Res.Modificar_Usuario;
            btnEliminar.Text = Res.Eliminar_Usuario;
            btnCrearUsuario.Text = Res.Crear_Usuario;

            dgvDatos.Columns["Nombre"].HeaderText = Res.Nombre_Persona;
            dgvDatos.Columns["Apellido"].HeaderText = Res.Apellido;
            dgvDatos.Columns["Documento"].HeaderText = Res.Documento;
            dgvDatos.Columns["Email"].HeaderText = Res.Correo_Electronico;
            dgvDatos.Columns["Descripcion"].HeaderText = Res.Rol;
            dgvDatos.Columns["Estado"].HeaderText = Res.Estado;
        }
    }
}
