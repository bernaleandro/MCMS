using BE;
using BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web.Security;
using System.Windows.Forms;
using UI.CultureInfo;

namespace UI.ChildForms
{
    public partial class frmCambiarContraseña : Form
    {
        public Usuario logueado;

        public frmCambiarContraseña(Usuario logueado)
        {
            this.logueado = logueado;

            InitializeComponent();
        }

        private void frmCambiarContraseña_Load(object sender, EventArgs e)
        {
            Manager manager = new BLL_Manager().ToList().Where(m => m.objUsuario.IDUsuario == logueado.IDUsuario).FirstOrDefault();

            System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(manager.objIdioma.CultureInfo);
            GetText();
        }

        private void btnCambiar_Click(object sender, EventArgs e)
        {
            if (txbClaveActual.Text == logueado.Clave)
            {
                if (txbConfirmarClave.Text == txbClave.Text)
                {
                    Usuario objusuario = new Usuario()
                    {
                        IDUsuario = logueado.IDUsuario,
                        objRol = new Rol()
                        {
                            IDRol = logueado.objRol.IDRol
                        },
                        Nombre = logueado.Nombre,
                        Apellido = logueado.Apellido,
                        Sexo = logueado.Sexo,
                        Email = logueado.Email,
                        Documento = logueado.Documento,
                        Telefono = logueado.Telefono,
                        Clave = txbClave.Text,
                        Estado = logueado.Estado,
                        IntentosFallidos = logueado.IntentosFallidos
                    };

                    bool editar = new BLL_Usuario().ModificarUsuario(objusuario);

                    if (editar != false)
                    {
                        RegistrarBitacora("Cambio Contraseña", 1);

                        icoOK.Visible = true;
                    }

                    icoErrorConfirmacion.Visible = false;
                }

                else
                {
                    icoErrorConfirmacion.Visible = true;
                }

                icoErrorActual.Visible = false;
            }

            else
            {
                icoErrorActual.Visible = true;
            }
        }

        private void icoOK_Click(object sender, EventArgs e)
        {
            icoOK.Visible = false;
        }

        private void txbClaveActual_IconRightClick(object sender, EventArgs e)
        {
            if (txbClaveActual.PasswordChar == '*')
            {
                txbClaveActual.PasswordChar = '\0';
                txbClaveActual.IconRight = Properties.Resources.view;
            }

            else
            {
                txbClaveActual.PasswordChar = '*';
                txbClaveActual.IconRight = Properties.Resources.hide;
            }

            txbClaveActual.Focus();
        }

        private void txbClave_IconRightClick(object sender, EventArgs e)
        {
            if (txbClave.PasswordChar == '*')
            {
                txbClave.PasswordChar = '\0';
                txbClave.IconRight = Properties.Resources.view;
            }

            else
            {
                txbClave.PasswordChar = '*';
                txbClave.IconRight = Properties.Resources.hide;
            }

            txbClave.Focus();
        }

        private void txbConfirmarClave_IconRightClick(object sender, EventArgs e)
        {
            if (txbConfirmarClave.PasswordChar == '*')
            {
                txbConfirmarClave.PasswordChar = '\0';
                txbConfirmarClave.IconRight = Properties.Resources.view;
            }

            else
            {
                txbConfirmarClave.PasswordChar = '*';
                txbConfirmarClave.IconRight = Properties.Resources.hide;
            }

            txbConfirmarClave.Focus();
        }

        private void RegistrarBitacora(string accion, int criticidad)
        {
            Bitacora objBitacora = new Bitacora()
            {
                Accion = accion,
                Modulo = "Cambiar Contraseña",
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
            lbl1.Text = Res.Contraseña_actual;
            lbl2.Text = Res.Nueva_contraseña;
            lbl3.Text = Res.Confirmar_contraseña;

            btnCambiar.Text = Res.Cambiar_Contraseña;

            ttpGlobo.SetToolTip(icoErrorActual, Res.CLAVEerror1);
            ttpGlobo.SetToolTip(icoErrorConfirmacion, Res.CLAVEerror2);
            ttpListo.SetToolTip(icoOK, Res.CLAVEok);
        }
    }
}
