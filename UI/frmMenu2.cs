using BE;
using BLL;
using FontAwesome.Sharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using UI.ChildForms;
using UI.CultureInfo;
using UI.ModalForms;

namespace UI
{
    public partial class frmMenu2 : Form
    {
        private static Usuario logueado; // Variable de caracter Class que almacena los datos del Usuario logueado
        private static Permisos permiso;
        bool read = false;

        public frmMenu2(Usuario usuario_login)
        {
            logueado = usuario_login;

            InitializeComponent();
        }

        int idproxturno;
        bool color;

        private void frmMenu2_Load(object sender, EventArgs e)
        {
            Manager manager = new BLL_Manager().ToList().Where(m => m.objUsuario.IDUsuario == logueado.IDUsuario).FirstOrDefault();

            System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(manager.objIdioma.CultureInfo);
            GetText();

            List<Permisos> permisos = new BLL_Permisos().ToList(logueado.objRol.IDRol);

            foreach (Control icobtn in pnlMenu.Controls) // Este foreach se encarga de MOSTRAR los botones del menu dependiendo del Rol del que ingreso.
            {
                if (icobtn is IconButton)
                {
                    bool findBtn = permisos.Any(menu => menu.objPatentes.IDPatente == icobtn.TabIndex) || icobtn.TabIndex == 0;

                    if (findBtn == false)
                    {
                        icobtn.Visible = false;
                    }
                }
            }

            if (logueado.Profesional == true)
            {
                btnAtencion.Visible = true;
            }

            Centro centro = new BLL_Centro().Datos();

            lblCentro.Text = centro.Nombre;
            lblDireccionCentro.Text = centro.Direccion;
            lblDirector.Text = centro.Director;

            if (manager.objIdioma.IDIdioma == 1)
            {
                if (logueado.Sexo == "Femenino")
                {
                    lblBienvenida.Text = "Bienvenida";
                }
            }

            lblUsuario.Text = logueado.Apellido + ", " + logueado.Nombre;
            lblUsuario2.Text = logueado.objRol.Descripcion + "  |  " + logueado.Apellido + ", " + logueado.Nombre;
            lblDocumento.Text = logueado.Documento;
            lblRol.Text = logueado.objRol.Descripcion;

            tmrHoy.Enabled = true;

            DateTime hoy = DateTime.Now;
            Turno turnoproximo;

            read = VerficarLectura(4);

            if (read)
            {
                btnConfiguracionUsuario.Text = Res.Contraseña;
            }

            if (logueado.Profesional)
            {
                pnlMenuProf.Visible = true;

                turnoproximo = new BLL_Turno().ToList().Where(t => t.Fecha >= hoy).Where(t => t.objProfesional.objUsuario.IDUsuario == logueado.IDUsuario).OrderBy(t => t.Fecha).FirstOrDefault();
            }

            else
            {
                pnlMenuPA.Visible = true;

                turnoproximo = new BLL_Turno().ToList().Where(t => t.Fecha >= hoy).OrderBy(t => t.Fecha).FirstOrDefault();
            }

            if (turnoproximo != null)
            {
                pnlDatosProximoTurno.Visible = true;
                lblProximoTurno.Visible = true;
                btnInfoTurno.Visible = true;

                lblProximoTurno.Text = turnoproximo.Fecha.ToString("g");
                lblPaciente.Text = turnoproximo.objPaciente.Apellido + ", " + turnoproximo.objPaciente.Nombre;
                lblProfesional.Text = turnoproximo.objProfesional.objUsuario.Apellido + ", " + turnoproximo.objProfesional.objUsuario.Nombre;
                idproxturno = turnoproximo.IDTurno;
            }

            if (turnoproximo == null)
            {
                pnlDatosProximoTurno.Visible = false;
                lblProximoTurno.Visible = false;
                btnInfoTurno.Visible = false;
            }

            lblDireccion.Text = "";
        }

        private void btnCrearTurno_Click(object sender, EventArgs e)
        {
            ColorButtonsDefault();

            btnCrearTurno.BackColor = Color.PaleTurquoise;
            btnCrearTurno.IconColor = ColorTranslator.FromHtml("#141414");

            lblDireccion.Text = Res.DIRECCION_Crear_Turno;

            color = false;
            BarColor(color);

            OpenChildForm(new frmCrearTurno(logueado.IDUsuario));
        }

        private void btnAtencion_Click(object sender, EventArgs e)
        {
            ColorButtonsDefault();

            btnAtencion.BackColor = Color.PaleTurquoise;
            btnAtencion.IconColor = ColorTranslator.FromHtml("#141414");

            lblDireccion.Text = Res.DIRECCION_Atencion;

            color = false;
            BarColor(color);

            OpenChildForm(new frmAtencion(logueado));
        }

        private void btnAgenda_Click(object sender, EventArgs e)
        {
            ColorButtonsDefault();

            btnAgenda.BackColor = Color.PaleTurquoise;
            btnAgenda.IconColor = ColorTranslator.FromHtml("#141414");

            lblDireccion.Text = Res.DIRECCION_Agenda;

            color = true;
            BarColor(color);

            read = VerficarLectura(2);

            OpenChildForm(new frmAgenda(logueado, read));
        }

        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            ColorButtonsDefault();

            btnUsuarios.BackColor = Color.PaleTurquoise;
            btnUsuarios.IconColor = ColorTranslator.FromHtml("#141414");

            lblDireccion.Text = Res.DIRECCION_Usuarios;

            color = true;
            BarColor(color);

            read = VerficarLectura(4);

            OpenChildForm(new frmUsuarios(this, logueado, read));
        }

        private void btnProfesionales_Click(object sender, EventArgs e)
        {
            ColorButtonsDefault();

            btnProfesionales.BackColor = Color.PaleTurquoise;
            btnProfesionales.IconColor = ColorTranslator.FromHtml("#141414");

            lblDireccion.Text = Res.DIRECCION_Profesionales;

            color = true;
            BarColor(color);

            read = VerficarLectura(5);

            OpenChildForm(new frmProfesionales(this, read, logueado.IDUsuario));
        }

        private void btnPacientes_Click(object sender, EventArgs e)
        {
            ColorButtonsDefault();

            btnPacientes.BackColor = Color.PaleTurquoise;
            btnPacientes.IconColor = ColorTranslator.FromHtml("#141414");

            lblDireccion.Text = Res.DIRECCION_Pacientes;

            color = true;
            BarColor(color);

            read = VerficarLectura(6);

            OpenChildForm(new frmPacientes(this, read, logueado.IDUsuario));
        }

        private void btnCentro_Click(object sender, EventArgs e)
        {
            ColorButtonsDefault();

            btnCentro.BackColor = Color.PaleTurquoise;
            btnCentro.IconColor = ColorTranslator.FromHtml("#141414");

            lblDireccion.Text = Res.DIRECCION_Centro;

            color = false;
            BarColor(color);

            OpenChildForm(new frmDatosCentro(this, logueado.IDUsuario));
        }

        private void btnRoles_Click(object sender, EventArgs e)
        {
            ColorButtonsDefault();

            btnRoles.BackColor = Color.PaleTurquoise;
            btnRoles.IconColor = ColorTranslator.FromHtml("#141414");

            lblDireccion.Text = Res.DIRECCION_Roles;

            color = false;
            BarColor(color);

            OpenChildForm(new frmRoles(logueado.IDUsuario));
        }

        private void btnMovimientos_Click(object sender, EventArgs e)
        {
            ColorButtonsDefault();

            btnMovimientos.BackColor = Color.PaleTurquoise;
            btnMovimientos.IconColor = ColorTranslator.FromHtml("#141414");

            lblDireccion.Text = Res.DIRECCION_Reg_;

            color = false;
            BarColor(color);

            OpenChildForm(new frmRegistros(this, logueado.IDUsuario));
        }

        private void btnConfiguracion_Click(object sender, EventArgs e)
        {
            ColorButtonsDefault();

            btnConfiguracion.BackColor = Color.PaleTurquoise;
            btnConfiguracion.IconColor = ColorTranslator.FromHtml("#141414");

            lblDireccion.Text = Res.DIRECCION_Configuracion;

            color = false;
            BarColor(color);

            OpenChildForm(new frmConfiguracion(this, logueado));
        }

        private void btnInfoSystem_Click(object sender, EventArgs e)
        {
            ColorButtonsDefault();

            btnInfoSystem.BackColor = Color.PaleTurquoise;
            btnInfoSystem.IconColor = ColorTranslator.FromHtml("#141414");

            lblDireccion.Text = Res.DIRECCION_Acerca_de;

            color = false;
            BarColor(color);

            OpenChildForm(new frmInfoSystem(logueado.IDUsuario));
        }

        private bool MaximizeClicked = false; // Variable que verifica si el formulario esta maximizado

        private void icoMaximize_Click(object sender, EventArgs e)
        {
            if (MaximizeClicked == false)
            {
                icoMaximize.IconChar = IconChar.CircleChevronDown;
                MaximizeClicked = true;

                FormSize(Screen.PrimaryScreen.WorkingArea.Width, Screen.PrimaryScreen.WorkingArea.Height);

                this.Border.BorderRadius = 0;
            }

            else
            {
                icoMaximize.IconChar = IconChar.CircleChevronUp;
                MaximizeClicked = false;

                FormSize(1400, 845);

                this.Border.BorderRadius = 20;
            }
        }

        private void FormSize(int width, int height)
        {
            this.Width = width;
            this.Height = height;

            this.Location = new System.Drawing.Point((Screen.PrimaryScreen.WorkingArea.Width - this.Width) / 2, (Screen.PrimaryScreen.WorkingArea.Height - this.Height) / 2);
        }

        private void icoMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }


        // Salir del formulario (Mostrar ventana de opciones)
        private void icoExit_Click(object sender, EventArgs e)
        {
            pnlExit.Visible = true;
        }

        // Cerrar la aplicacion
        private void btnExit_Click(object sender, EventArgs e)
        {
            bool endsession = new BLL_SessionManager().FinalizarSesion(logueado.IDUsuario);

            Application.Exit();
        }

        // Volver (Cerrar ventana de opciones)
        private void icoReturn_Click(object sender, EventArgs e)
        {
            bool endsession = new BLL_SessionManager().FinalizarSesion(logueado.IDUsuario);

            pnlExit.Visible = false;
            RegistrarBitacora("Logout", 1);

            BarColor(color);
        }

        // Salir del formulario y volver al login
        private void btnLogin_Click(object sender, EventArgs e)
        {
            RegistrarBitacora("Logout", 1);

            this.Close();
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {

        }

        private void btnInformacion_Click(object sender, EventArgs e)
        {
            mdfrmInfoUsuario mdfrmInfoUsuario = new mdfrmInfoUsuario(logueado.IDUsuario, logueado.IDUsuario); // Dos ID para la informacion del logueado y el manager
            mdfrmInfoUsuario.ShowDialog();
        }

        private void btnConfiguracionUsuario_Click(object sender, EventArgs e)
        {
            bool editar = true;
            bool inicio = true;

            read = VerficarLectura(4);

            if (read == false)
            {
                lblDireccion.Text = Res.DIRECCION_Conf__Usuario;

                OpenChildForm(new frmDatosUsuario(logueado, editar, inicio, logueado.IDUsuario));
            }

            else
            {
                lblDireccion.Text = Res.DIRECCION_Conf__Clave;

                OpenChildForm(new frmCambiarContraseña(logueado));
            }
        }

        private void tmrHoy_Tick(object sender, EventArgs e)
        {
            DateTime hoy = DateTime.Now;
            lblHoy.Text = hoy.ToString("d") + "  |  " + hoy.ToString("t");
        }

        private void btnInfoTurno_Click(object sender, EventArgs e)
        {
            mdfrmInfoTurno mdfrmInfoTurno = new mdfrmInfoTurno(idproxturno, logueado.IDUsuario);
            mdfrmInfoTurno.ShowDialog();
        }

        // ===== EVENTOS =============================================================================================================================================================

        private static Form activeForm = null; // Variable de caracter Form que verifica el subformulario activo en el formulario

        // Abrir subformulario
        private void OpenChildForm(Form childForm)
        {
            if (activeForm != null)
            {
                activeForm.Close();
            }

            activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            pnlChildForm.Controls.Add(childForm);
            pnlChildForm.Tag = childForm;

            childForm.BringToFront();
            childForm.Show();
        }

        private void ColorButtonsDefault()
        {
            btnCrearTurno.BackColor = ColorTranslator.FromHtml("#141414");
            btnAtencion.BackColor = ColorTranslator.FromHtml("#141414");
            btnAgenda.BackColor = ColorTranslator.FromHtml("#141414");
            btnUsuarios.BackColor = ColorTranslator.FromHtml("#141414");
            btnProfesionales.BackColor = ColorTranslator.FromHtml("#141414");
            btnPacientes.BackColor = ColorTranslator.FromHtml("#141414");
            btnCentro.BackColor = ColorTranslator.FromHtml("#141414");
            btnRoles.BackColor = ColorTranslator.FromHtml("#141414");
            btnMovimientos.BackColor = ColorTranslator.FromHtml("#141414");
            btnConfiguracion.BackColor = ColorTranslator.FromHtml("#141414");
            btnInfoSystem.BackColor = ColorTranslator.FromHtml("#141414");

            btnCrearTurno.IconColor = Color.Gray;
            btnAtencion.IconColor = Color.Gray;
            btnAgenda.IconColor = Color.Gray;
            btnUsuarios.IconColor = Color.Gray;
            btnProfesionales.IconColor = Color.Gray;
            btnPacientes.IconColor = Color.Gray;
            btnCentro.IconColor = Color.Gray;
            btnRoles.IconColor = Color.Gray;
            btnMovimientos.IconColor = Color.Gray;
            btnConfiguracion.IconColor = Color.Gray;
            btnInfoSystem.IconColor = Color.Gray;
        }

        public void ModificarDireccion(string direccion)
        {
            lblDireccion.Text = direccion;
        }

        public bool VerficarLectura(int index)
        {
            bool read = false;

            permiso = new BLL_Permisos().ToList(logueado.objRol.IDRol).Where(per => per.objPatentes.IDPatente == index).FirstOrDefault();

            if (permiso != null)
            {
                read = permiso.SoloLectura;
            }

            else
            {
                read = true;
            }

            return read;
        }

        public void BarColor(bool color)
        {
            if (color)
            {
                pnlBar.FillColor = ColorTranslator.FromHtml("#CFEDEF");
                btnMenu.BackColor = ColorTranslator.FromHtml("#CFEDEF");
                btnMenu.IconColor = ColorTranslator.FromHtml("#004040");
                btnMenu.ForeColor = ColorTranslator.FromHtml("#004040");
                lblDireccion.BackColor = ColorTranslator.FromHtml("#CFEDEF");
                lblDireccion.ForeColor = ColorTranslator.FromHtml("#004040");
                icoMaximize.BackColor = ColorTranslator.FromHtml("#CFEDEF");
                icoMinimize.BackColor = ColorTranslator.FromHtml("#CFEDEF");
                icoExit.BackColor = ColorTranslator.FromHtml("#CFEDEF");
                icoMaximize.IconColor = ColorTranslator.FromHtml("#004040");
                icoMinimize.IconColor = ColorTranslator.FromHtml("#004040");
            }

            else
            {
                pnlBar.FillColor = ColorTranslator.FromHtml("#0A0A0A");
                btnMenu.BackColor = ColorTranslator.FromHtml("#0A0A0A");
                btnMenu.IconColor = Color.Gray;
                btnMenu.ForeColor = Color.Gray;
                lblDireccion.BackColor = ColorTranslator.FromHtml("#0A0A0A");
                lblDireccion.ForeColor = ColorTranslator.FromHtml("#3C3C3C");
                icoMaximize.BackColor = ColorTranslator.FromHtml("#0A0A0A");
                icoMinimize.BackColor = ColorTranslator.FromHtml("#0A0A0A");
                icoExit.BackColor = ColorTranslator.FromHtml("#0A0A0A");
                icoMaximize.IconColor = ColorTranslator.FromHtml("#646464");
                icoMinimize.IconColor = ColorTranslator.FromHtml("#646464");
            }
        }

        private void RegistrarBitacora(string accion, int criticidad)
        {
            Bitacora objBitacora = new Bitacora()
            {
                Accion = accion,
                Modulo = "Menu",
                Criticidad = criticidad,
                objUsuario = new Usuario()
                {
                    IDUsuario = logueado.IDUsuario
                }
            };

            int registrado = new BLL_Bitacora().Registrar(objBitacora);
        }

        public void GetText()
        {
            lbl1.Text = Res.Desea_Salir_al_Menu;
            lbl2.Text = Res.Iniciar;
            lbl3.Text = Res.Centro;
            lbl4.Text = Res.Direccion_;
            lbl5.Text = Res.Director_;
            lbl6.Text = Res.Rol_;
            lbl7.Text = Res.Documento_;
            lbl8.Text = Res.Proximo_Turno;
            lbl9.Text = Res.Paciente_;
            lbl10.Text = Res.Profesional_;
            lbl11.Text = Res.MENUerror1;
            lblBienvenida.Text = Res.Bienvenido;

            btnLogin.Text = Res.Volver_a_inicio_de_sesion;
            btnExit.Text = Res.Salir_de_la_aplicacion;
            btnConfiguracion2.Text = Res.Configuracion;
            btnAgenda2.Text = Res.Agenda;
            btnCrearTurno2.Text = Res.Nuevo_Turno;
            btnAtencion2.Text = Res.Atencion;
            btnInformacion.Text = Res.Ver_mas;
            btnConfiguracionUsuario.Text = Res.Configuracion;

            ttpGlobo.SetToolTip(btnCrearTurno, Res.Crear_Turno);
            ttpGlobo.SetToolTip(btnAtencion, Res.Atencion);
            ttpGlobo.SetToolTip(btnAgenda, Res.Agenda);
            ttpGlobo.SetToolTip(btnCentro, Res.Centro_Medico);
            ttpGlobo.SetToolTip(btnUsuarios, Res.Usuarios);
            ttpGlobo.SetToolTip(btnProfesionales, Res.Profesionales);
            ttpGlobo.SetToolTip(btnPacientes, Res.Pacientes);
            ttpGlobo.SetToolTip(btnRoles, Res.Roles___Accesibilidad);
            ttpGlobo.SetToolTip(btnConfiguracion, Res.Configuracion);
            ttpGlobo.SetToolTip(btnInfoSystem, Res.Acerca_del_sistema);
        }

        private void pnlChildForm_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
