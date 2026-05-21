using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BE;
using BLL;
using FontAwesome.Sharp;
using UI.CultureInfo;
using UI.ModalForms;
using UI.Utilities;

namespace UI
{
    public partial class frmDatosUsuario : Form
    {
        private static Usuario seleccionado, copia;
        bool edicion, inicio;

        int id, idrol;
        string Sexousu, clave, documento;
        bool Estadousu = false;
        bool profesional = false;

        public frmDatosUsuario(Usuario usuario_seleccionado, bool editar_usuario, bool form_inicio, int id)
        {
            seleccionado = usuario_seleccionado;
            edicion = editar_usuario;
            inicio = form_inicio;
            this.id = id;

            InitializeComponent();
        }

        private void frmDatosUsuario_Load(object sender, EventArgs e)
        {
            Manager manager = new BLL_Manager().ToList().Where(m => m.objUsuario.IDUsuario == id).FirstOrDefault();

            System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(manager.objIdioma.CultureInfo);
            GetText();

            List<Rol> ListRol = new BLL_Rol().ToList();

            foreach (Rol item in ListRol) // Este foreach se encarga de GUARDAR los roles y el Id de los roles en las ComboBox de Rol.
            {
                cmbRol.Items.Add(new OpcionCombo() 
                { 
                    Valor = item.IDRol, 
                    Texto = item.Descripcion 
                });
            }

            cmbRol.DisplayMember = "Texto";
            cmbRol.ValueMember = "Valor";
            cmbRol.SelectedIndex = -1;

            copia = DatosUsuario(); // Creo una copia en caso de modificar los datos que se regrese al menu sin guardar ningun dato

            btnDesbloqueado_Click(null, null);

            // Si edicion es verdadero entonces se sobreescriben los datos
            if (edicion == true)
            {
                ckbProfesional.Visible = false;
                txbNombre.Text = seleccionado.Nombre.ToString();
                txbApellido.Text = seleccionado.Apellido.ToString();

                if (seleccionado.Sexo == "Masculino")
                {
                    btnSexoM_Click(null, null);
                }

                else if (seleccionado.Sexo == "Femenino")
                {
                    btnSexoF_Click(null, null);
                }

                else
                {
                    btnSexoO_Click(null, null);
                }

                txbEmail.Text = seleccionado.Email.ToString();
                txbDocumento.Text = seleccionado.Documento.ToString();
                txbTelefono.Text = seleccionado.Telefono;
                clave = seleccionado.Clave.ToString();

                if (seleccionado.Estado == true)
                {
                    btnBloqueado_Click(null, null);
                }

                txbID.Text = seleccionado.IDUsuario.ToString();
                txbIntentos.Text = seleccionado.IntentosFallidos.ToString();
                pnlClave.Visible = true;

                copia = DatosUsuario(); // Vuelvo a copiar para que almacene los datos cargados por la modificacion de un usuario

                btnAplicar.Text = Res.Modificar_Usuario;
            }

            // En caso que se haya entrado desde el menu
            if (inicio)
            {
                pnlEstado.Visible = false;
                pnlClave.Visible = false;
                pnlCambiarClave.Visible = true;
                btnSalir.Visible = false;
                btnAplicar.Location = new System.Drawing.Point(332, 611);
                btnAplicar.Width = 638;
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            idrol = copia.objRol.IDRol;
            txbNombre.Text = copia.Nombre;
            txbApellido.Text = copia.Apellido;
            Sexousu = copia.Sexo;
            txbEmail.Text = copia.Email;
            txbDocumento.Text = copia.Documento;
            txbTelefono.Text = copia.Telefono;
            Estadousu = copia.Estado;

            this.Close();
        }

        private void btnSexoM_Click(object sender, EventArgs e)
        {
            btnSexoM.FillColor = Color.PaleTurquoise;
            btnSexoF.FillColor = ColorTranslator.FromHtml("#1E1E1E");
            btnSexoO.FillColor = ColorTranslator.FromHtml("#1E1E1E");

            btnSexoM.ForeColor = ColorTranslator.FromHtml("#3C3C3C");
            btnSexoF.ForeColor = ColorTranslator.FromHtml("#3C3C3C");
            btnSexoO.ForeColor = ColorTranslator.FromHtml("#3C3C3C");

            btnSexoM.BorderColor = Color.PaleTurquoise;
            btnSexoF.BorderColor = ColorTranslator.FromHtml("#1E1E1E");
            btnSexoO.BorderColor = ColorTranslator.FromHtml("#1E1E1E");

            Sexousu = "Masculino";
        }

        private void btnSexoF_Click(object sender, EventArgs e)
        {
            btnSexoM.FillColor = ColorTranslator.FromHtml("#1E1E1E");
            btnSexoF.FillColor = Color.PaleVioletRed;
            btnSexoO.FillColor = ColorTranslator.FromHtml("#1E1E1E");

            btnSexoM.ForeColor = ColorTranslator.FromHtml("#3C3C3C");
            btnSexoF.ForeColor = ColorTranslator.FromHtml("#3C3C3C");
            btnSexoO.ForeColor = ColorTranslator.FromHtml("#3C3C3C");

            btnSexoM.BorderColor = ColorTranslator.FromHtml("#1E1E1E");
            btnSexoF.BorderColor = Color.PaleVioletRed;
            btnSexoO.BorderColor = ColorTranslator.FromHtml("#1E1E1E");

            Sexousu = "Femenino";
        }

        private void btnSexoO_Click(object sender, EventArgs e)
        {
            btnSexoM.FillColor = ColorTranslator.FromHtml("#1E1E1E");
            btnSexoF.FillColor = ColorTranslator.FromHtml("#1E1E1E");
            btnSexoO.FillColor = Color.WhiteSmoke;

            btnSexoM.ForeColor = ColorTranslator.FromHtml("#3C3C3C");
            btnSexoF.ForeColor = ColorTranslator.FromHtml("#3C3C3C");
            btnSexoO.ForeColor = ColorTranslator.FromHtml("#3C3C3C");

            btnSexoM.BorderColor = ColorTranslator.FromHtml("#1E1E1E");
            btnSexoF.BorderColor = ColorTranslator.FromHtml("#1E1E1E");
            btnSexoO.BorderColor = Color.WhiteSmoke;

            Sexousu = "Otro";
        }

        private void btnBloqueado_Click(object sender, EventArgs e)
        {
            btnBloqueado.FillColor = Color.PaleTurquoise;
            btnDesbloqueado.FillColor = ColorTranslator.FromHtml("#1E1E1E");

            btnBloqueado.ForeColor = ColorTranslator.FromHtml("#3C3C3C");
            btnDesbloqueado.ForeColor = ColorTranslator.FromHtml("#3C3C3C");

            btnBloqueado.BorderColor = Color.PaleTurquoise;
            btnDesbloqueado.BorderColor = ColorTranslator.FromHtml("#1E1E1E");

            Estadousu = true;

            btnAplicar.Enabled = true;
        }

        private void btnDesbloqueado_Click(object sender, EventArgs e)
        {
            btnDesbloqueado.FillColor = Color.PaleTurquoise;
            btnBloqueado.FillColor = ColorTranslator.FromHtml("#1E1E1E");

            btnDesbloqueado.ForeColor = ColorTranslator.FromHtml("#3C3C3C");
            btnBloqueado.ForeColor = ColorTranslator.FromHtml("#3C3C3C");

            btnDesbloqueado.BorderColor = Color.PaleTurquoise;
            btnBloqueado.BorderColor = ColorTranslator.FromHtml("#1E1E1E");

            Estadousu = false;

            btnAplicar.Enabled = true;
        }

        private void btnReestablecerClave_Click(object sender, EventArgs e)
        {
            clave = txbApellido.Text + txbDocumento.Text;

            lbl9.Text = Res.Contraseña_restablecida;
            lbl9.ForeColor = Color.PaleTurquoise;
            btnReestablecerClave.Visible = false;
        }

        private void ckbProfesional_CheckStateChanged(object sender, EventArgs e)
        {
            if (ckbProfesional.Checked)
            {
                icoRol.IconChar = IconChar.UserMd;

                profesional = true;
            }

            else
            {
                icoRol.IconChar = IconChar.UserTie;

                profesional = false;
            }
        }

        private void btnPermisos_Click(object sender, EventArgs e)
        {
            mdfrmPermisos mdfrmPermisos = new mdfrmPermisos(idrol, id);
            mdfrmPermisos.ShowDialog();
        }

        // Se aplican los datos para el usuario
        private void btnAplicar_Click(object sender, EventArgs e)
        {
            // int idseleccionado = Convert.ToInt32(txbID.Text);

            bool validar = DatosCompletos();

            if (validar)
            {
                pnlError.Visible = false;

                // Se crea un nuevo usuario
                if (edicion == false)
                {
                    clave = txbApellido.Text + txbDocumento.Text;

                    Usuario existente = new BLL_Usuario().ToList().Where(u => u.Documento == txbDocumento.Text).FirstOrDefault();
                    Paciente pac_existente = new BLL_Paciente().ToList().Where(p => p.Documento == txbDocumento.Text).FirstOrDefault();

                    if (existente == null && pac_existente == null)
                    {
                        Usuario objusuario = DatosUsuario();

                        if (objusuario != null)
                        {
                            int new_idusuario = new BLL_Usuario().RegistrarUsuario(objusuario);

                            if (new_idusuario != 0)
                            {
                                RegistrarBitacora("Crear Usuario", 2);

                                this.Close();
                            }

                            txbID.Text = new_idusuario.ToString();

                            // Si se crea un Usuario con rol de profesional se debe registrar un nuevo Profesional tambien
                            if (profesional)
                            {
                                Profesional objprofesional = new Profesional()
                                {
                                    Especialidad = "-",
                                    Consultorio = "-",
                                    Matricula = "-",
                                    objUsuario = new Usuario()
                                    {
                                        IDUsuario = Convert.ToInt32(txbID.Text)
                                    }
                                };

                                int new_idProfesional = new BLL_Profesional().RegistrarProfesional(objprofesional);

                                if (new_idProfesional != 0)
                                {
                                    RegistrarBitacora("Registrar Profesional", 2);

                                    this.Close();
                                }
                            }
                        }

                        icoErrorDocumento.Visible = false;
                    }

                    else
                    {
                        icoErrorDocumento.Visible = true;
                    }
                }

                // Se modifica el usuario
                else
                {
                    Usuario existente = new BLL_Usuario().ToList().Where(u => u.Documento == txbDocumento.Text).FirstOrDefault();
                    Paciente pac_existente = new BLL_Paciente().ToList().Where(p => p.Documento == txbDocumento.Text).FirstOrDefault();

                    if ((existente == null && pac_existente == null) || existente.IDUsuario == Convert.ToInt32(txbID.Text))
                    {
                        if (inicio)
                        {
                            if (txbClaveActual.Text == seleccionado.Clave)
                            {
                                if (txbConfirmarClave.Text == txbClave.Text)
                                {
                                    clave = txbClave.Text;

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

                        Usuario objusuario = DatosUsuario();

                        if (objusuario != null)
                        {
                            bool editar = new BLL_Usuario().ModificarUsuario(objusuario);

                            if (editar != false)
                            {
                                RegistrarBitacora("Modificar Usuario", 2);

                                if (Estadousu)
                                {
                                    bool bloquear = new BLL_Usuario().Bloquear(Convert.ToInt32(txbID.Text));

                                    if (bloquear)
                                    {
                                        this.Close();
                                    }
                                }

                                else
                                {
                                    bool desbloquear = new BLL_Usuario().Desbloquear(Convert.ToInt32(txbID.Text));

                                    if (desbloquear)
                                    {
                                        this.Close();
                                    }
                                }
                            }
                        }

                        icoErrorDocumento.Visible = false;
                    }

                    else
                    {
                        icoErrorDocumento.Visible = true;
                    }
                }
            }

            else
            {
                pnlError.Visible = true;
            }
        }

        private void txbDocumento_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }

            if (txbDocumento.Text.Length >= 10 && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
            if (char.IsDigit(e.KeyChar) && txbDocumento.Text.Length < 10)
            {
                // Formatea según tus especificaciones (punto después de los primeros dos dígitos y otro punto después de los siguientes tres)
                if (txbDocumento.Text.Length == 2)
                {
                    txbDocumento.Text += ".";
                }
                else if (txbDocumento.Text.Length == 6)
                {
                    txbDocumento.Text += ".";
                }
            }

            // Posiciona el cursor al final del texto después del formato
            txbDocumento.SelectionStart = txbDocumento.Text.Length;
        }

        private void txbTelefono_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permite solo caracteres numéricos y la tecla de retroceso (Backspace)
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }

            // Limita la longitud total del texto a 10 caracteres
            if (txbTelefono.Text.Length >= 12 && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }

            // Formatea automáticamente el número de teléfono
            if (char.IsDigit(e.KeyChar) && txbTelefono.Text.Length < 12)
            {
                // Formatea según tus especificaciones (espacio después de los primeros dos dígitos y guión después de los siguientes cuatro)
                if (txbTelefono.Text.Length == 2)
                {
                    txbTelefono.Text += " ";
                }
                else if (txbTelefono.Text.Length == 7)
                {
                    txbTelefono.Text += "-";
                }
            }

            // Posiciona el cursor al final del texto después del formato
            txbTelefono.SelectionStart = txbTelefono.Text.Length;
        }

        private void cmbRol_SelectionChangeCommitted(object sender, EventArgs e)
        {
            Rol seleccionado = new BLL_Rol().ToList().Where(r => r.IDRol == Convert.ToInt32(((OpcionCombo)cmbRol.SelectedItem).Valor)).FirstOrDefault();

            idrol = seleccionado.IDRol;
            lblRol.Text = seleccionado.Descripcion;

            icoRol.Visible = true;
            lblRol.Visible = true;
            lblRol2.Visible = true;
            btnPermisos.Visible = true;
        }

        public Usuario DatosUsuario()
        {
            Usuario objusuario = new Usuario()
            {
                IDUsuario = Convert.ToInt32(txbID.Text),
                objRol = new Rol()
                {
                    IDRol = idrol
                },
                Nombre = txbNombre.Text,
                Apellido = txbApellido.Text,
                Sexo = Sexousu,
                Email = txbEmail.Text,
                Documento = txbDocumento.Text,
                Telefono = txbTelefono.Text,
                Clave = clave,
                Estado = Estadousu,
                IntentosFallidos = Convert.ToInt32(txbIntentos.Text),
                Profesional = profesional
            };

            return objusuario;
        }

        public bool DatosCompletos()
        {
            bool completos = false;

            if (txbNombre.Text != ""
                && txbApellido.Text != ""
                && Sexousu != null
                && txbEmail.Text != ""
                && txbDocumento.Text != ""
                && txbTelefono.Text != ""
                && cmbRol.SelectedIndex >= 0
                )
            {
                completos = true;
            }

            return completos;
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
                    IDUsuario = id
                }
            };

            int registrado = new BLL_Bitacora().Registrar(objBitacora);
        }

        private void GetText()
        {
            lbl1.Text = Res.Rol_del_usuario;
            lbl2.Text = Res.Rol;
            lbl3.Text = Res.Nombre_Persona;
            lbl4.Text = Res.Apellido;
            lbl5.Text = Res.Sexo_;
            lbl6.Text = Res.Numero_de_Documento;
            lbl7.Text = Res.Numero_de_Telefono;
            lbl8.Text = Res.Correo_Electronico;
            lbl9.Text = Res.Contraseña;
            lbl10.Text = Res.Estado_del_usuario;
            lbl11.Text = Res.Cambiar_Contraseña;
            lbl12.Text = Res.Contraseña_actual;
            lbl13.Text = Res.Nueva_contraseña;
            lbl14.Text = Res.Confirmar_Asistencia;
            lbl15.Text = Res.ERRORcompleta;
            lblRol2.Text = Res.Seleccionado_;

            btnPermisos.Text = Res.Ver_permisos_de_este_rol;
            btnSexoM.Text = Res.Masculino;
            btnSexoF.Text = Res.Femenino;
            btnSexoO.Text = Res.Otro;
            btnReestablecerClave.Text = Res.Restablecer;
            btnBloqueado.Text = Res.Bloqueado;
            btnDesbloqueado.Text = Res.Desbloqueado;
            btnSalir.Text = Res.Volver_a_Usuarios;
            btnAplicar.Text = Res.Crear_Usuario;

            ckbProfesional.Text = Res.El_usuario_es_un_medico_profesional;

            ttpGlobo.SetToolTip(icoErrorDocumento, Res.ERRORdocumento);
            ttpGlobo.SetToolTip(icoErrorActual, Res.CLAVEerror1);
            ttpGlobo.SetToolTip(icoErrorConfirmacion, Res.CLAVEerror2);
        }
    }
}
