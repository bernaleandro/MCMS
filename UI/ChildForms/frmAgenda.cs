using BE;
using BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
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
    public partial class frmAgenda : Form
    {
        private static Turno seleccionado;
        private static Usuario logueado;
        bool read;
        string paciente, profesional;
        DateTime fecha;

        public frmAgenda(Usuario menu, bool read)
        {
            logueado = menu;
            this.read = read;

            InitializeComponent();
        }

        private void frmAgenda_Load(object sender, EventArgs e)
        {
            Manager manager = new BLL_Manager().ToList().Where(m => m.objUsuario.IDUsuario == logueado.IDUsuario).FirstOrDefault();

            System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(manager.objIdioma.CultureInfo);
            GetText();

            DateTime hoy = DateTime.Now;
           
            // Turno del dia

            Turno turnohoy = new BLL_Turno().ToList().Where(t => t.Fecha == hoy).FirstOrDefault();

            if (turnohoy != null && turnohoy.Estado == "Solicitado")
            {
                Turno objTurno = new Turno()
                {
                    IDTurno = turnohoy.IDTurno,
                    Estado = "Espera"
                };

                bool cancelar = new BLL_Turno().ModificarEstado(objTurno);
            }

            // Turno pasado

            Turno pasado = new BLL_Turno().ToList().Where(t => t.Fecha < hoy).FirstOrDefault();

            if (pasado != null && (pasado.Estado == "Espera" || pasado.Estado == "Solicitado"))
            {
                Turno objTurno = new Turno()
                {
                    IDTurno = pasado.IDTurno,
                    Estado = "Ausente"
                };

                bool ausentar = new BLL_Turno().ModificarEstado(objTurno);
            }

            List<Turno> listTurno = new BLL_Turno().ToList();

            foreach (Turno t in listTurno)
            {
                int rowIndex = dgvDatos.Rows.Add(new object[]
                {
                    t.IDTurno,
                    t.Fecha.ToString("g"),
                    t.objPaciente.IDPaciente,
                    t.objPaciente.Apellido + ", " + t.objPaciente.Nombre,
                    t.objPaciente.ObraSocial,
                    t.objProfesional.IDProfesional,
                    t.objProfesional.objUsuario.IDUsuario,
                    t.objProfesional.objUsuario.Apellido + ", " + t.objProfesional.objUsuario.Nombre,
                    t.objProfesional.Especialidad,
                    t.Motivo,
                    t.Atencion,
                    t.Precio == 0 ? "Sin precio" : t.Precio.ToString(),              
                    t.Estado,
                });

                if (t.Estado.Equals("Cancelado", StringComparison.OrdinalIgnoreCase))
                {
                    dgvDatos.Rows[rowIndex].DefaultCellStyle.BackColor = Color.Firebrick;
                    dgvDatos.Rows[rowIndex].DefaultCellStyle.ForeColor = Color.Black;
                }

                if (t.Estado.Equals("Espera", StringComparison.OrdinalIgnoreCase))
                {
                    dgvDatos.Rows[rowIndex].DefaultCellStyle.BackColor = Color.Goldenrod;
                    dgvDatos.Rows[rowIndex].DefaultCellStyle.ForeColor = Color.Black;
                }

                if (t.Estado.Equals("Confirmado", StringComparison.OrdinalIgnoreCase))
                {
                    dgvDatos.Rows[rowIndex].DefaultCellStyle.BackColor = Color.PaleGreen;
                    dgvDatos.Rows[rowIndex].DefaultCellStyle.ForeColor = Color.Black;
                }

                if (t.Estado.Equals("Ausente", StringComparison.OrdinalIgnoreCase))
                {
                    dgvDatos.Rows[rowIndex].DefaultCellStyle.BackColor = Color.IndianRed;
                    dgvDatos.Rows[rowIndex].DefaultCellStyle.ForeColor = Color.Black;
                }
            }

            if(read) // Puede tener un error
            {
                int cont = 0;

                if (dgvDatos.Rows.Count > 0)
                {
                    foreach (DataGridViewRow row in dgvDatos.Rows)
                    {
                        if (row.Cells["IDUsuario"].Value.ToString().Trim().ToUpper().Contains(logueado.IDUsuario.ToString().Trim().ToUpper()))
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

            List<Profesional> list = new BLL_Profesional().ToList();

            foreach(Profesional item in list)
            {
                cmbProfesional.Items.Add(new OpcionCombo()
                {
                    Valor = item.IDProfesional,
                    Texto = item.objUsuario.Apellido + ", " + item.objUsuario.Nombre
                });
            }

            cmbProfesional.DisplayMember = "Texto";
            cmbProfesional.ValueMember = "Valor";
            cmbProfesional.SelectedIndex = 0;

            // Asegúrate de que la columna de fecha use el tipo de datos DateTime.
            dgvDatos.Columns["Fecha"].ValueType = typeof(DateTime);

            // Luego, puedes establecer la propiedad SortMode en la columna para permitir la ordenación.
            dgvDatos.Columns["Fecha"].SortMode = DataGridViewColumnSortMode.Automatic;

        }

        private void dgvDatos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            pnlTurno.Visible = true;

            lblFecha.Text = dgvDatos.CurrentRow.Cells["Fecha"].Value.ToString();
            txbID.Text = dgvDatos.CurrentRow.Cells["IDTurno"].Value.ToString();
            paciente = dgvDatos.CurrentRow.Cells["Paciente"].Value.ToString();
            profesional = dgvDatos.CurrentRow.Cells["Profesional"].Value.ToString();

            Turno objTurno = new BLL_Turno().ToList().Where(usu => usu.IDTurno == Convert.ToInt32(txbID.Text)).FirstOrDefault();

            seleccionado = objTurno;

            fecha = seleccionado.Fecha;

            if(objTurno.Estado == "Cancelado")
            {
                DefaultPanelTurno();

                icoEstado.IconColor = Color.Firebrick;
                icoEstado.IconChar = FontAwesome.Sharp.IconChar.FileCircleXmark;

                btnCancelar.Text = Res.Eliminar_Turno;
                btnCancelar.FillColor = Color.Firebrick;
                btnCancelar.ForeColor = ColorTranslator.FromHtml("#0A0A0A");
            }

            else if (objTurno.Estado == "Espera")
            {
                DefaultPanelTurno();

                icoEstado.IconColor = Color.Goldenrod;
                icoEstado.IconChar = FontAwesome.Sharp.IconChar.FileCircleQuestion;

                btnConfirmar.Visible = true;
            }

            else if (objTurno.Estado == "Confirmado")
            {
                DefaultPanelTurno();

                icoEstado.IconColor = Color.PaleGreen;
                icoEstado.IconChar = FontAwesome.Sharp.IconChar.FileCircleCheck;

                btnCancelar.Text = Res.Eliminar_Turno;
                btnCancelar.FillColor = Color.Firebrick;
                btnCancelar.ForeColor = ColorTranslator.FromHtml("#0A0A0A");
            }

            else if (objTurno.Estado == "Ausente")
            {
                DefaultPanelTurno();

                icoEstado.IconColor = Color.IndianRed;
                icoEstado.IconChar = FontAwesome.Sharp.IconChar.FileCircleExclamation;

                btnCancelar.Text = Res.Eliminar_Turno;
                btnCancelar.FillColor = Color.Firebrick;
                btnCancelar.ForeColor = ColorTranslator.FromHtml("#0A0A0A");
            }

            else if (objTurno.Estado == "Atendido")
            {
                DefaultPanelTurno();

                icoEstado.IconColor = Color.PaleGreen;
                icoEstado.IconChar = FontAwesome.Sharp.IconChar.FileCircleCheck;

                btnConfirmar.Visible = true;
            }

            else
            {
                DefaultPanelTurno();
            }

            if(read)
            {
                btnCancelar.Visible = false;
                btnConfirmar.Visible = false;
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if(btnCancelar.Text == Res.Cancelar_Turno)
            {
                int flag = 3;

                using (var modal = new mdfrmEliminar(flag, logueado.IDUsuario))
                {
                    var result = modal.ShowDialog();

                    if (result == DialogResult.OK)
                    {
                        Turno objTurno = new Turno()
                        {
                            IDTurno = Convert.ToInt32(txbID.Text),
                            Estado = "Cancelado"
                        };

                        bool cancelar = new BLL_Turno().ModificarEstado(objTurno);

                        if (cancelar)
                        {
                            DataGridViewRow fila = dgvDatos.CurrentRow;
                            fila.Cells["Estado"].Value = objTurno.Estado;

                            RegistrarBitacora("Cancelar Turno", 2);
                            RegistrarControl("Cancelado");

                            btnCancelar.FillColor = Color.Firebrick;
                            btnCancelar.ForeColor = ColorTranslator.FromHtml("#0A0A0A");

                            dgvDatos.CurrentRow.DefaultCellStyle.BackColor = Color.Firebrick;
                            dgvDatos.CurrentRow.DefaultCellStyle.ForeColor = Color.Black;

                            pnlTurno.Visible = false;
                        }
                    }
                }
            }

            else
            {
                int flag = 4;

                using (var modal = new mdfrmEliminar(flag, logueado.IDUsuario))
                {
                    var result = modal.ShowDialog();

                    if (result == DialogResult.OK)
                    {
                        Turno objTurno = new Turno()
                        {
                            IDTurno = Convert.ToInt32(txbID.Text)
                        };

                        bool cancelar = new BLL_Turno().Eliminar(objTurno);

                        if (cancelar)
                        {
                            dgvDatos.Rows.Remove(dgvDatos.CurrentRow);

                            RegistrarBitacora("Eliminar Turno", 1);
                            RegistrarControl("Eliminado");

                            pnlTurno.Visible = false;
                        }
                    }
                }
            }
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            Turno objTurno = new Turno()
            {
                IDTurno = Convert.ToInt32(txbID.Text),
                Estado = "Confirmado"
            };

            bool confirmado = new BLL_Turno().ModificarEstado(objTurno);

            if (confirmado)
            {
                RegistrarBitacora("Confirmar Turno", 1);
                RegistrarControl("Confirmado");

                pnlTurno.Visible = false;
            }
        }

        private void btnInformacion_Click(object sender, EventArgs e)
        {
            mdfrmInfoTurno mdfrmInfoTurno = new mdfrmInfoTurno(seleccionado.IDTurno, logueado.IDUsuario);
            mdfrmInfoTurno.ShowDialog();
        }

        private void btnBusqueda_Click(object sender, EventArgs e)
        {
            int cont = 0;

            if (dgvDatos.Rows.Count > 0)
            {
                foreach (DataGridViewRow row in dgvDatos.Rows)
                {
                    if (row.Cells["Profesional"].Value.ToString().Trim().ToUpper().Contains(cmbProfesional.Text.Trim().ToUpper())
                        && row.Cells["Fecha"].Value.ToString().Trim().ToUpper().Contains(dtpFecha.Text.Trim().ToUpper()))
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

        void DefaultPanelTurno()
        {
            icoEstado.IconColor = ColorTranslator.FromHtml("#3C3C3C");
            icoEstado.IconChar = FontAwesome.Sharp.IconChar.FileText;

            btnConfirmar.Visible = false;
            btnCancelar.Visible = true;
            btnCancelar.Text = Res.Cancelar_Turno;
            btnCancelar.FillColor = ColorTranslator.FromHtml("#1E1E1E");
            btnCancelar.ForeColor = Color.Firebrick;
        }

        private void RegistrarBitacora(string accion, int criticidad)
        {
            Bitacora objBitacora = new Bitacora()
            {
                Accion = accion,
                Modulo = "Agenda",
                Criticidad = criticidad,
                objUsuario = new Usuario()
                {
                    IDUsuario = logueado.IDUsuario
                }
            };

            int registrado = new BLL_Bitacora().Registrar(objBitacora);
        }

        private void RegistrarControl(string estado) // Control de Cambios
        {
            Control_Turnos objControl = new Control_Turnos()
            {
                Paciente = paciente,
                Profesional = profesional,
                Estado = estado,
                FechaTurno = fecha,
            };

            int registrado = new BLL_Control_Turnos().Registrar(objControl);
        }

        private void GetText()
        {
            lbl1.Text = Res.Profesional_;
            lbl2.Text = Res.DGVnoencontrado;
            lbl3.Text = Res.Fecha_Hora_;

            btnBusqueda.Text = Res.Buscar;
            btnInformacion.Text = Res.Ver_Informacion;
            btnConfirmar.Text = Res.Confirmar_Asistencia;
            btnCancelar.Text = Res.Cancelar_Turno;

            dgvDatos.Columns["Fecha"].HeaderText = Res.Fecha_Hora;
            dgvDatos.Columns["Paciente"].HeaderText = Res.Paciente;
            dgvDatos.Columns["ObraSocial"].HeaderText = Res.Obra_Social;
            dgvDatos.Columns["Profesional"].HeaderText = Res.Profesional;
            dgvDatos.Columns["Especialidad"].HeaderText = Res.Especialidad;
            dgvDatos.Columns["Atencion"].HeaderText = Res.Atencion;
            dgvDatos.Columns["Precio"].HeaderText = Res.Precio_Particular;
            dgvDatos.Columns["Estado"].HeaderText = Res.Estado;
        }
    }
}
