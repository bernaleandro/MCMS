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
    public partial class mdfrmCrearRol : Form
    {
        int accion;
        string nombre;
        int idrol, idrol_seleccionado, idpatente, idpermiso, id;
        List<Permisos> permisos_rol;

        public mdfrmCrearRol(string nombre, int idrol, int id)
        {
            this.nombre = nombre;
            this.idrol = idrol;
            this.id = id;

            InitializeComponent();
        }

        private void mdfrmCrearRol_Load(object sender, EventArgs e)
        {
            Manager manager = new BLL_Manager().ToList().Where(m => m.objUsuario.IDUsuario == id).FirstOrDefault();

            System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(manager.objIdioma.CultureInfo);
            GetText();

            lblRol.Text = nombre;

            List<Patentes> listPatentes = new BLL_Patentes().ToList();

            foreach (Patentes p in listPatentes)
            {
                dgvPatentes.Rows.Add(new object[]
                {
                    p.IDPatente,
                    p.NombrePatente
                });
            }

            List<Rol> listRol = new BLL_Rol().ToList();

            foreach (Rol r in listRol)
            {
                dgvRoles.Rows.Add(new object[]
                {
                    r.IDRol,
                    r.Descripcion
                });
            }
        }

        private void dgvPatentes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            pnlPatente.Visible = true;
            pnlRol.Visible = false;
            pnlPermiso.Visible = false;
            accion = 1;

            idpatente = Convert.ToInt32(dgvPatentes.CurrentRow.Cells["IDPatente"].Value);
            lblPatente.Text = dgvPatentes.CurrentRow.Cells["Patente"].Value.ToString();

            if (idpatente == 1
                || idpatente == 3
                || idpatente == 7)
            {
                ckbAcceso.Visible = false;
            }

            else
            {
                ckbAcceso.Visible = true;
            }

            if (idpatente == 1)
            {
                icoPatente.IconChar = FontAwesome.Sharp.IconChar.FileText;
            }

            else if (idpatente == 2)
            {
                icoPatente.IconChar = FontAwesome.Sharp.IconChar.CalendarWeek;
            }

            else if (idpatente == 3)
            {
                icoPatente.IconChar = FontAwesome.Sharp.IconChar.HospitalWide;
            }

            else if (idpatente == 4)
            {
                icoPatente.IconChar = FontAwesome.Sharp.IconChar.UserGroup;
            }

            else if (idpatente == 5)
            {
                icoPatente.IconChar = FontAwesome.Sharp.IconChar.UserMd;
            }

            else if (idpatente == 6)
            {
                icoPatente.IconChar = FontAwesome.Sharp.IconChar.UserInjured;
            }

            else if (idpatente == 7)
            {
                icoPatente.IconChar = FontAwesome.Sharp.IconChar.DoorOpen;
            }

            else
            {
                icoPatente.IconChar = FontAwesome.Sharp.IconChar.CommentMedical;
            }

            btnAccion.Text = Res.Agregar_permiso;
            btnAccion.ForeColor = Color.PaleTurquoise;
            icoAccion.IconChar = FontAwesome.Sharp.IconChar.ArrowAltCircleLeft;
        }

        private void dgvRoles_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            idrol_seleccionado = Convert.ToInt32(dgvRoles.CurrentRow.Cells["IDRol_"].Value);
            lblRolSeleccionado.Text = dgvRoles.CurrentRow.Cells["Descripcion"].Value.ToString();

            pnlPatente.Visible = false;
            pnlRol.Visible = true;
            pnlPermiso.Visible = false;
            accion = 2;

            permisos_rol = new BLL_Permisos().ToList(idrol_seleccionado);

            btnAccion.Text = Res.Agregar_permisos;
            btnAccion.ForeColor = Color.PaleTurquoise;
            icoAccion.IconChar = FontAwesome.Sharp.IconChar.ArrowAltCircleLeft;
        }

        private void btnPermisos_Click(object sender, EventArgs e)
        {
            mdfrmPermisos mdfrmPermisos = new mdfrmPermisos(idrol_seleccionado, id);
            mdfrmPermisos.ShowDialog();
        }

        private void dgvPermisos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            idpermiso = Convert.ToInt32(dgvPermisos.CurrentRow.Cells["IDPermiso_"].Value);
            idpatente = Convert.ToInt32(dgvPermisos.CurrentRow.Cells["IDPatente_"].Value);
            lblPermiso.Text = dgvPermisos.CurrentRow.Cells["Patente_"].Value.ToString();
            lblAcceso.Text = dgvPermisos.CurrentRow.Cells["Acceso"].Value.ToString();

            pnlPatente.Visible = false;
            pnlRol.Visible = false;
            pnlPermiso.Visible = true;
            accion = 3;

            if (idpatente == 1)
            {
                icoPermiso.IconChar = FontAwesome.Sharp.IconChar.FileText;
            }

            else if (idpatente == 2)
            {
                icoPermiso.IconChar = FontAwesome.Sharp.IconChar.CalendarWeek;
            }

            else if (idpatente == 3)
            {
                icoPermiso.IconChar = FontAwesome.Sharp.IconChar.HospitalWide;
            }

            else if (idpatente == 4)
            {
                icoPermiso.IconChar = FontAwesome.Sharp.IconChar.UserGroup;
            }

            else if (idpatente == 5)
            {
                icoPermiso.IconChar = FontAwesome.Sharp.IconChar.UserMd;
            }

            else if (idpatente == 6)
            {
                icoPermiso.IconChar = FontAwesome.Sharp.IconChar.UserInjured;
            }

            else if (idpatente == 7)
            {
                icoPermiso.IconChar = FontAwesome.Sharp.IconChar.DoorOpen;
            }

            else
            {
                icoPermiso.IconChar = FontAwesome.Sharp.IconChar.CommentMedical;
            }

            btnAccion.Text = Res.Quitar_permisos;
            btnAccion.ForeColor = Color.Firebrick;
            icoAccion.IconChar = FontAwesome.Sharp.IconChar.ArrowAltCircleRight;
        }

        private void btnAccion_Click(object sender, EventArgs e)
        {
            if (idpatente != 0 || idpermiso != 0 || idrol_seleccionado != 0)
            {
                int agregado;

                if (accion == 1)
                {
                    Permisos permisos = new Permisos()
                    {
                        SoloLectura = ckbAcceso.Checked,
                        objPatentes = new Patentes()
                        {
                            IDPatente = idpatente
                        },
                        objRol = new Rol()
                        {
                            IDRol = idrol
                        }
                    };

                    agregado = new BLL_Permisos().Agregar(permisos);

                    if (agregado != 0)
                    {
                        ckbAcceso.Checked = false;
                        pnlPatente.Visible = false;
                        idpatente = 0;

                        dgvPatentes.Rows.Remove(dgvPatentes.CurrentRow);
                        dgvPermisos.Rows.Clear();

                        List<Permisos> listPermisos = new BLL_Permisos().ToList(idrol);

                        foreach (Permisos p in listPermisos)
                        {
                            dgvPermisos.Rows.Add(new object[]
                            {
                                p.IDPermiso,
                                p.objPatentes.IDPatente,
                                p.objPatentes.NombrePatente,
                                p.SoloLectura == true ? Res.Solo_Lectura : Res.Completo
                            });
                        }
                    }
                }

                else if (accion == 2)
                {                 
                    foreach (Permisos p in permisos_rol)
                    {
                        Permisos existente = new BLL_Permisos().ToList(idrol).Where(ex => ex.objPatentes.IDPatente == p.objPatentes.IDPatente).FirstOrDefault();

                        if (existente == null)
                        {
                            int id = p.objPatentes.IDPatente;

                            Permisos permisos = new Permisos()
                            {
                                SoloLectura = p.SoloLectura,
                                objPatentes = new Patentes()
                                {
                                    IDPatente = id
                                },
                                objRol = new Rol()
                                {
                                    IDRol = idrol
                                }
                            };

                            agregado = new BLL_Permisos().Agregar(permisos);

                            if (agregado != 0)
                            {
                                foreach (DataGridViewRow row in dgvPatentes.Rows)
                                {
                                    if (row.Cells["IDPatente"].Value != null && Convert.ToInt32(row.Cells["IDPatente"].Value) == id)
                                    {
                                        dgvPatentes.Rows.Remove(row);
                                        break;
                                    }
                                }

                                dgvPermisos.Rows.Clear();

                                List<Permisos> listPermisos = new BLL_Permisos().ToList(idrol);

                                foreach (Permisos pe in listPermisos)
                                {
                                    dgvPermisos.Rows.Add(new object[]
                                    {
                                    pe.IDPermiso,
                                    pe.objPatentes.IDPatente,
                                    pe.objPatentes.NombrePatente,
                                    pe.SoloLectura == true ? Res.Solo_Lectura : Res.Completo
                                    });
                                }
                            }
                        }                      
                    }
                }

                else
                {
                    Permisos permisos = new Permisos()
                    {
                        IDPermiso = idpermiso,
                        objPatentes = new Patentes()
                        {
                            IDPatente = idpatente,
                            NombrePatente = lblPermiso.Text
                        }
                    };

                    bool eliminado = new BLL_Permisos().Eliminar(permisos);

                    if (eliminado)
                    {
                        pnlPermiso.Visible = false;
                        idpermiso = 0;

                        dgvPermisos.Rows.Remove(dgvPermisos.CurrentRow);

                        dgvPatentes.Rows.Add(new object[]
                        {
                            permisos.objPatentes.IDPatente,
                            permisos.objPatentes.NombrePatente
                        });

                        dgvPatentes.Sort(dgvPatentes.Columns["IDPatente"], ListSortDirection.Ascending);
                    }
                }
            }           
        }

        private void btnFinalizar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void GetText()
        {
            lbl1.Text = Res.Aplicar_para_;
            lbl2.Text = Res.Permisos_del_nuevo_rol;
            lbl3.Text = Res.Lista_de_patentes;
            lbl4.Text = Res.Lista_de_roles;
            lbl5.Text = Res.Seleccionado_;
            lbl6.Text = Res.Acceso_;
            lbl7.Text = Res.Seleccionado_;
            lbl8.Text = Res.Seleccionado_;

            btnAccion.Text = Res.Agregar_permiso;
            btnPermisos.Text = Res.Ver_permisos;
            btnFinalizar.Text = Res.Finalizar;

            ckbAcceso.Text = Res.El_usuario_solo_podra_leer;

            dgvPermisos.Columns["Patente_"].HeaderText = Res.Permiso;
            dgvPermisos.Columns["Acceso"].HeaderText = Res.Acceso;
        }
    }
}
