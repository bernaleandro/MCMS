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

namespace UI.ChildForms
{
    public partial class frmRoles : Form
    {
        int id, idrol;

        public frmRoles(int id)
        {
            this.id = id;

            InitializeComponent();
        }

        private void frmRoles_Load(object sender, EventArgs e)
        {
            Manager manager = new BLL_Manager().ToList().Where(m => m.objUsuario.IDUsuario == id).FirstOrDefault();

            System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(manager.objIdioma.CultureInfo);
            GetText();

            List<Rol> listRol = new BLL_Rol().ToList();

            foreach (Rol r in listRol)
            {
                dgvDatos.Rows.Add(new object[]
                {
                    r.IDRol,
                    r.Descripcion
                });
            }
        }

        private void dgvDatos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            pnlRol.Visible = true;
            idrol = Convert.ToInt32(dgvDatos.CurrentRow.Cells["IDRol"].Value);
            lblNombre.Text = dgvDatos.CurrentRow.Cells["Descripcion"].Value.ToString();

            dgvPermisos.Rows.Clear();

            List<Permisos> listPermisos = new BLL_Permisos().ToList(idrol);

            foreach (Permisos p in listPermisos)
            {
                dgvPermisos.Rows.Add(new object[]
                {
                    p.objPatentes.NombrePatente,
                    p.SoloLectura == true ? Res.Solo_Lectura : Res.Completo 
                });
            }

            if (idrol == 1)
            {
                btnEliminar.Visible = false;
            }

            else
            {
                btnEliminar.Visible = true;
            }
        }

        private void btnCrear_Click(object sender, EventArgs e)
        {
            if(txbDescripcion.Text == "")
            {
                icoError.Visible = true;
            }

            else
            {              
                Rol existente = new BLL_Rol().ToList().Where(r => r.Descripcion == txbDescripcion.Text).FirstOrDefault();

                if (existente == null)
                {
                    Rol rol = new Rol()
                    {
                        Descripcion = txbDescripcion.Text
                    };

                    int creado = new BLL_Rol().Crear(rol);

                    if (creado != 0)
                    {
                        icoError.Visible = false;
                        pnlRol.Visible = false;

                        dgvDatos.Rows.Add(new object[]
                        {
                            creado,
                            txbDescripcion.Text
                        });

                        RegistrarBitacora("Crear Rol", 3);

                        mdfrmCrearRol mdfrmCrearRol = new mdfrmCrearRol(txbDescripcion.Text, creado, id);
                        mdfrmCrearRol.ShowDialog();
                    }                  
                }

                else
                {
                    icoError.Visible = true;
                }

                txbDescripcion.Text = "";
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            int flag = 5;

            using (var modal = new mdfrmEliminar(flag, id))
            {
                var result = modal.ShowDialog();

                if (result == DialogResult.OK)
                {
                    bool eliminado = new BLL_Rol().Eliminar(idrol);

                    if (eliminado)
                    {
                        dgvDatos.Rows.Remove(dgvDatos.CurrentRow);

                        RegistrarBitacora("Eliminar Rol", 3);

                        pnlRol.Visible = false;
                    }
                }
            }
        }

        private void RegistrarBitacora(string accion, int criticidad)
        {
            Bitacora objBitacora = new Bitacora()
            {
                Accion = accion,
                Modulo = "Roles y Accesibilidad",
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
            lbl1.Text = Res.Roles;
            lbl2.Text = Res.Descripcion_del_rol_;
            lbl3.Text = Res.Lista_de_Permisos;
            lbl4.Text = Res.Crear_rol;
            lbl5.Text = Res.Descripcion_del_rol;

            btnEliminar.Text = Res.Eliminar_rol;
            btnCrear.Text = Res.Crear_rol_y_agregar_permisos;

            dgvDatos.Columns["Descripcion"].HeaderText = Res.Descripcion;
            dgvPermisos.Columns["Nombre"].HeaderText = Res.Permiso;
            dgvPermisos.Columns["Lectura"].HeaderText = Res.Acceso;
        }
    }
}
