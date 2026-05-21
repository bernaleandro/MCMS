using FontAwesome.Sharp;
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
using System.Xml.Linq;
using BE;
using BLL;
using System.Drawing.Text;
using UI.Utilities;
using UI.CultureInfo;

namespace UI
{
    public partial class frmLogin2 : Form
    {
        int ID = 0;
        int intentos = 0;
        bool bloqueado = false;

        public frmLogin2()
        {
            InitializeComponent();
        }

        private void frmLogin2_Load(object sender, EventArgs e)
        {
            System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo("es-AR");
            GetText();

            List<Idioma> ListIdioma = new BLL_Idioma().ToList();

            foreach (Idioma item in ListIdioma) // Este foreach se encarga de GUARDAR los roles y el Id de los roles en las ComboBox de Rol.
            {
                cmbIdioma.Items.Add(new OpcionCombo()
                {
                    Valor = item.IDIdioma,
                    Texto = item.NombreIdioma
                });
            }

            cmbIdioma.DisplayMember = "Texto";
            cmbIdioma.ValueMember = "Valor";
            cmbIdioma.SelectedIndex = 0;
        }

        /* --------------------------------------------------------------------- APLICACION DE BUTTONS --------------------------------------------------------------------- */

        private void txbDocumento_TextChanged(object sender, EventArgs e)
        {
            Usuario objUsuario = new BLL_Usuario().ToList().Where(usu => usu.Documento == txbDocumento.Text).FirstOrDefault();

            if (objUsuario != null)
            {
                pnlClave.Visible = true;
                btnIngresar.Visible = true;

                lblRol.Text = objUsuario.objRol.Descripcion;
                lblNombre.Text = objUsuario.Apellido + ", " + objUsuario.Nombre;

                ID = objUsuario.IDUsuario;
                intentos = objUsuario.IntentosFallidos;
                bloqueado = objUsuario.Estado;
            }

            else
            {
                if (txbDocumento.Text != "")
                {
                    pnlClave.Visible = false;
                    pnlErrorDocumento.Visible = true;
                }

                else
                {
                    pnlErrorDocumento.Visible = false;
                    pnlClave.Visible = false;
                }

                btnIngresar.Visible = false;
            }
        }

        private void cmbIdioma_SelectionChangeCommitted(object sender, EventArgs e)
        {
            Idioma idioma = new BLL_Idioma().ToList().Where(i => i.IDIdioma == Convert.ToInt32(((OpcionCombo)cmbIdioma.SelectedItem).Valor)).FirstOrDefault();

            System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(idioma.CultureInfo);
            GetText();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            Usuario objUsuario = new BLL_Usuario().ToList().Where(usu => usu.Documento == txbDocumento.Text && usu.Clave == txbPassword.Text).FirstOrDefault();

            string contraseña = txbPassword.Text;

            if (objUsuario != null)
            {
                if (objUsuario.Estado)
                {
                    pnlLogin.Visible = false;
                    pnlUsuarioBloqueado.Visible = true;
                    pnlError.Visible = false;
                }

                else
                {
                    // Uso el metodo desbloquear para reestablecer los intentos si logra iniciar sesion
                    bool desbloquear = new BLL_Usuario().Desbloquear(ID);

                    if (desbloquear)
                    {
                        int sesion = new BLL_SessionManager().IniciarSesion(ID);

                        RegistrarBitacora("Usuario Logueado", 1);

                        frmMenu2 frmMenu2 = new frmMenu2(objUsuario);

                        frmMenu2.Show();
                        this.Hide();

                        frmMenu2.FormClosing += frm_Closing;
                    }
                }
            }

            else
            {
                if (bloqueado)
                {
                    pnlLogin.Visible = false;
                    pnlUsuarioBloqueado.Visible = true;
                    pnlError.Visible = false;
                }

                else
                {
                    bool error = new BLL_Usuario().ContadorIntentos(ID);

                    if (error)
                    {
                        pnlError.Visible = true;

                        txbPassword.Text = "";

                        if (intentos >= 3)
                        {
                            bool bloquear = new BLL_Usuario().Bloquear(ID);

                            if (bloquear)
                            {
                                RegistrarBitacora("Usuario Bloqueado", 3);

                                pnlLogin.Visible = false;
                                pnlUsuarioBloqueado.Visible = true;
                                pnlError.Visible = false;
                            }
                        }
                    }
                }
            }
        }

        private void icoMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void icoExit_Click(object sender, EventArgs e)
        {
            pnlExit.Visible = true;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void icoReturn_Click(object sender, EventArgs e)
        {
            pnlExit.Visible = false;
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            pnlLogin.Visible = true;
            pnlUsuarioBloqueado.Visible = false;

            lbl2.ForeColor = Color.PaleTurquoise;
            lbl3.ForeColor = Color.PaleTurquoise;

            txbDocumento.Text = "";
            txbPassword.Text = "";
        }

        private void txbPassword_IconRightClick(object sender, EventArgs e)
        {
            if (txbPassword.PasswordChar == '*')
            {
                txbPassword.PasswordChar = '\0';
                txbPassword.IconRight = Properties.Resources.view;
            }

            else
            {
                txbPassword.PasswordChar = '*';
                txbPassword.IconRight = Properties.Resources.hide;
            }

            txbPassword.Focus();
        }

        private void frm_Closing(object sender, FormClosingEventArgs e) // Este evento se encarga de LIMPIAR todas las TextBox cuando se vuelva a este formulario.
        {
            txbDocumento.Text = "";
            txbPassword.Text = "";
            pnlExit.Visible = false;
            pnlError.Visible = false;
            lbl2.ForeColor = Color.PaleTurquoise;
            lbl3.ForeColor = Color.PaleTurquoise;

            this.Show();
        }

        private void RegistrarBitacora(string accion, int criticidad)
        {
            Bitacora objBitacora = new Bitacora()
            {
                Accion = accion,
                Modulo = "Login",
                Criticidad = criticidad,
                objUsuario = new Usuario()
                {
                    IDUsuario = ID
                }
            };

            int registrado = new BLL_Bitacora().Registrar(objBitacora);
        }

        private void GetText()
        {
            lbl1.Text = Res.Iniciar_Sesion;
            lbl2.Text = Res.Numero_de_Documento;
            lbl3.Text = Res.Contraseña;
            lbl4.Text = Res.LOGINerror1;
            lbl5.Text = Res.LOGINbloqueado;
            lbl6.Text = Res.LOGINerror2;

            btnExit.Text = Res.Salir;
            btnIngresar.Text = Res.Ingresar;
            btnReturn.Text = Res.Iniciar_con_otra_cuenta;
        }
    }
}
