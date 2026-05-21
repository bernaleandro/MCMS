using BE;
using BLL;
using FontAwesome.Sharp;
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
using System.Web.UI.WebControls;
using System.Windows.Controls.Primitives;
using System.Windows.Forms;
using System.Windows.Navigation;
using UI.CultureInfo;

namespace UI
{
    public partial class frmDatosPaciente : Form
    {
        private static Paciente seleccionado, copia;
        bool edicion;
        int id;

        string Sexopac;
        public frmDatosPaciente(Paciente paciente_seleccionado, bool editar_paciente, int id)
        {
            seleccionado = paciente_seleccionado;
            edicion = editar_paciente;
            this.id = id;

            InitializeComponent();
        }

        private void frmDatosPaciente_Load(object sender, EventArgs e)
        {
            Manager manager = new BLL_Manager().ToList().Where(m => m.objUsuario.IDUsuario == id).FirstOrDefault();

            System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(manager.objIdioma.CultureInfo);
            GetText();

            copia = DatosPaciente(); // Creo una copia en caso de modificar los datos que se regrese al menu sin guardar ningun dato

            if (edicion)
            {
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
                txbTelefono.Text = seleccionado.Telefono.ToString();

                // Separo la variable Direccion en Calle y Localidad
                string direccion = seleccionado.Direccion.ToString();
                string[] partesDireccion = direccion.Split(',');

                txbCalle.Text = partesDireccion[0].Trim();
                txbLocalidad.Text = partesDireccion[1].Trim();

                cmbObraSocial.Text = seleccionado.ObraSocial.ToString();
                txbAltura.Text = seleccionado.objFicha.Altura.ToString();
                txbPeso.Text = seleccionado.objFicha.Peso.ToString();

                cmbSangre.Text = seleccionado.objFicha.TipoSangre.ToString();

                txbIDPaciente.Text = seleccionado.IDPaciente.ToString();

                // Lo separo para usarlo tambien en la lista
                int IDFicha = seleccionado.objFicha.IDFicha;
                txbIDFicha.Text = IDFicha.ToString();

                copia = DatosPaciente(); // Vuelvo a copiar para que almacene los datos cargados por la modificacion de un paciente

                btnAplicar.Text = Res.Modificar_Paciente;

                pnlErrorObservacion.Visible = false;

                // Mostramos tabla de Observaciones
                List<Observaciones> listobservaciones = new BLL_Observaciones().ToList(IDFicha);

                foreach (Observaciones o in listobservaciones)
                {
                    dgvDatos.Rows.Add(new object[]
                    {
                        o.IDObservaciones,
                        o.Tipo,
                        o.Nombre,
                        o.objFicha.IDFicha
                    });
                }
            }

            else
            {
                pnlFicha.Width = 603;
                pnlFicha.Height = 131;
            }
        }

        private void dgvDatos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            pnlObservacion.Visible = true;

            lblObservacion.Text = dgvDatos.CurrentRow.Cells["Nombre"].Value.ToString();
            txbIDObservacion.Text = dgvDatos.CurrentRow.Cells["IDObservacion"].Value.ToString();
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

            Sexopac = "Masculino";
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

            Sexopac = "Femenino";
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

            Sexopac = "Otro";
        }

        private void btnAplicar_Click(object sender, EventArgs e)
        {
            bool validar = DatosCompletos();

            if (validar)
            {
                if(edicion == false)
                {
                    Paciente existente = new BLL_Paciente().ToList().Where(p => p.Documento == txbDocumento.Text).FirstOrDefault();
                    Usuario usu_existente = new BLL_Usuario().ToList().Where(u => u.Documento == txbDocumento.Text).FirstOrDefault();

                    if (existente == null && usu_existente == null)
                    {
                        Ficha_Medica objficha = DatosFicha();
                        Paciente objpaciente = DatosPaciente();

                        if (objpaciente != null)
                        {
                            int new_idpaciente = new BLL_Paciente().RegistrarPaciente(objpaciente, objficha);

                            if (new_idpaciente != 0)
                            {
                                RegistrarBitacora("Registrar Paciente", 1);

                                this.Close();
                            }

                            txbIDPaciente.Text = new_idpaciente.ToString();
                        }

                        icoErrorDocumento.Visible = false;
                    }

                    else
                    {
                        icoErrorDocumento.Visible = true;
                    }
                }

                // Se modifica el paciente
                else
                {
                    Paciente existente = new BLL_Paciente().ToList().Where(p => p.Documento == txbDocumento.Text).FirstOrDefault();
                    Usuario usu_existente = new BLL_Usuario().ToList().Where(u => u.Documento == txbDocumento.Text).FirstOrDefault();

                    if ((existente == null && usu_existente == null) || (existente.IDPaciente == Convert.ToInt32(txbIDPaciente.Text))) // Si el numero no existe o es igual al que ya tenia, lo edite
                    {
                        Ficha_Medica objficha = DatosFicha();
                        Paciente objpaciente = DatosPaciente();

                        if (objpaciente != null)
                        {
                            bool editado = new BLL_Paciente().ModificarPaciente(objpaciente, objficha);

                            if (editado)
                            {
                                RegistrarBitacora("Modificar Paciente", 2);

                                this.Close();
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

        private void btnAgregarObservacion_Click(object sender, EventArgs e)
        {
            Observaciones objObs = new Observaciones()
            { 
                Tipo = cmbTipo.Text,
                Nombre = txbNombreObservacion.Text,
                objFicha = new Ficha_Medica()
                {
                    IDFicha = Convert.ToInt32(txbIDFicha.Text),
                }
            };

            int agregado = new BLL_Observaciones().Agregar(objObs);
            int newid = agregado;

            if(agregado != 0)
            {
                int v = dgvDatos.Rows.Add(new object[]
                {
                    newid,
                    cmbTipo.Text,
                    txbNombreObservacion.Text,
                    txbIDFicha.Text
                });

                cmbTipo.SelectedIndex = -1;
                txbNombreObservacion.Text = "";
                btnAgregarObservacion.Enabled = false;
            }
        }

        private void btnEliminarObservacion_Click(object sender, EventArgs e)
        {
            Observaciones objobservaciones = new Observaciones()
            {
                IDObservaciones = Convert.ToInt32(txbIDObservacion.Text)
            };

            bool eliminar = new BLL_Observaciones().Eliminar(objobservaciones);

            if (eliminar == true)
            {
                dgvDatos.Rows.Remove(dgvDatos.CurrentRow);
                pnlObservacion.Visible = false;
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            txbNombre.Text = copia.Nombre;
            txbApellido.Text = copia.Apellido;
            Sexopac = copia.Sexo;
            txbEmail.Text = copia.Email;
            txbDocumento.Text = copia.Documento;
            txbTelefono.Text = copia.Telefono;
            cmbObraSocial.Text = copia.ObraSocial;

            string direccion = copia.Direccion.ToString();
            string[] partesDireccion = direccion.Split(',');

            txbCalle.Text = partesDireccion[0].Trim();
            txbLocalidad.Text = partesDireccion[1].Trim();


            this.Close();
        }

        private void cmbTipo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            btnAgregarObservacion.Enabled = true;
        }

        public Ficha_Medica DatosFicha()
        {
            Ficha_Medica objficha = new Ficha_Medica()
            {
                IDFicha = Convert.ToInt32(txbIDFicha.Text),
                Altura = Convert.ToDecimal(txbAltura.Text),
                Peso = Convert.ToDecimal(txbPeso.Text),
                TipoSangre = cmbSangre.Text,
            };

            return objficha;
        }

        public Paciente DatosPaciente()
        {
            string direccion = txbCalle.Text + ", " + txbLocalidad.Text;

            Paciente objpaciente = new Paciente()
            {
                IDPaciente = Convert.ToInt32(txbIDPaciente.Text),
                Nombre = txbNombre.Text,
                Apellido = txbApellido.Text,
                Sexo = Sexopac,
                Email = txbEmail.Text,
                Documento = txbDocumento.Text,
                Telefono = txbTelefono.Text,
                Direccion = direccion,
                ObraSocial = cmbObraSocial.Text,
                objFicha = new Ficha_Medica
                {
                    IDFicha = Convert.ToInt32(txbIDFicha.Text),
                }
            };

            return objpaciente;
        }

        public bool DatosCompletos()
        {
            bool completos = false;

            if (txbNombre.Text != ""
                && txbApellido.Text != ""
                && Sexopac != null
                && txbEmail.Text != ""
                && txbDocumento.Text != ""
                && txbTelefono.Text != ""
                && txbCalle.Text != ""
                && txbLocalidad.Text != ""
                && txbAltura.Text != ""
                && txbPeso.Text != ""
                && cmbSangre.Text != "")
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
                Modulo = "Pacientes",
                Criticidad = criticidad,
                objUsuario = new Usuario()
                {
                    IDUsuario = id
                }
            };

            int registrado = new BLL_Bitacora().Registrar(objBitacora);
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

        private void txbAltura_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permite solo caracteres numéricos, la tecla de retroceso (Backspace) y una coma después del primer dígito
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }

            // Limita la longitud total del texto a 5 caracteres (incluyendo la coma)
            if (txbAltura.Text.Length >= 4 && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }

            // Inserta una coma después del primer dígito
            if (char.IsDigit(e.KeyChar) && txbAltura.Text.Length == 1 && e.KeyChar != (char)Keys.Back)
            {
                txbAltura.Text += ",";
                txbAltura.SelectionStart = txbAltura.Text.Length;
            }
        }

        private void txbPeso_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permite solo caracteres numéricos y la tecla de retroceso (Backspace)
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }

            // Limita la longitud total del texto a 2 caracteres
            if (txbPeso.Text.Length >= 3 && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void GetText()
        {
            lbl1.Text = Res.Nombre_Persona;
            lbl2.Text = Res.Apellido;
            lbl3.Text = Res.Correo_Electronico;
            lbl4.Text = Res.Numero_de_Documento;
            lbl5.Text = Res.Numero_de_Telefono;
            lbl6.Text = Res.Calle_y_Numero;
            lbl7.Text = Res.Localidad;
            lbl8.Text = Res.Obra_Social;
            lbl9.Text = Res.Ficha_Medica_del_Paciente;
            lbl10.Text = Res.Altura;
            lbl11.Text = Res.Peso;
            lbl12.Text = Res.Tipo_de_Sangre;
            lbl13.Text = Res.Observacion;
            lbl14.Text = Res.Nombre_de_la_observacion;
            lbl15.Text = Res.Seleccionado_;
            lbl16.Text = Res.ERRORcompleta;
            lbl17.Text = Res.DATPACficha;

            btnSexoM.Text = Res.Masculino;
            btnSexoF.Text = Res.Femenino;
            btnSexoO.Text = Res.Otro;
            btnAgregarObservacion.Text = Res.Agregar_Observacion;
            btnEliminarObservacion.Text = Res.Eliminar_Observacion;
            btnSalir.Text = Res.Volver_a_Pacientes;
            btnAplicar.Text = Res.Registrar_Paciente;

            dgvDatos.Columns["Tipo"].HeaderText = Res.Tipo;
            dgvDatos.Columns["Nombre"].HeaderText = Res.Nombre;

            ttpGlobo.SetToolTip(icoErrorDocumento, Res.ERRORdocumento);
        }
    }
}
