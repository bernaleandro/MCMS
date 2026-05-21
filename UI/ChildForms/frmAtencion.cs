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
    public partial class frmAtencion : Form
    {
        public Usuario logueado;
        int idpaciente, idprofesional;
        
        public frmAtencion(Usuario logueado)
        {
            this.logueado = logueado;

            InitializeComponent();
        }

        private void frmAtencion_Load(object sender, EventArgs e)
        {
            Manager manager = new BLL_Manager().ToList().Where(m => m.objUsuario.IDUsuario == logueado.IDUsuario).FirstOrDefault();

            System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(manager.objIdioma.CultureInfo);
            GetText();
        }

        private void btnTurno_Click(object sender, EventArgs e)
        {
            using (var modal = new mdfrmTurnos(logueado, logueado.IDUsuario))
            {
                var result = modal.ShowDialog();

                if (result == DialogResult.OK)
                {
                    pnlDatosTurno.Visible = true;
                    pnlConsulta.Visible = true;

                    txbIDTurno.Text = modal.propTurno.IDTurno.ToString();
                    idprofesional = modal.propTurno.objProfesional.IDProfesional;
                    idpaciente = modal.propTurno.objPaciente.IDPaciente;
                    lblFecha.Text = modal.propTurno.Fecha.ToString();
                    lblPaciente.Text = modal.propTurno.objPaciente.Apellido + ", " + modal.propTurno.objPaciente.Nombre;
                    lblMotivo.Text = modal.propTurno.Motivo;

                    Paciente paciente = new BLL_Paciente().ToList().Where(p => p.IDPaciente == idpaciente).FirstOrDefault();

                    List<Observaciones> listobservaciones = new BLL_Observaciones().ToList(paciente.objFicha.IDFicha);

                    foreach (Observaciones o in listobservaciones)
                    {
                        dgvFicha.Rows.Add(new object[]
                        {
                        o.IDObservaciones,
                        o.Tipo,
                        o.Nombre,
                        o.objFicha.IDFicha
                        });
                    }

                    txbAltura.Text = paciente.objFicha.Altura.ToString();
                    txbPeso.Text = paciente.objFicha.Peso.ToString();
                    cmbSangre.Text = paciente.objFicha.TipoSangre.ToString();

                    List<Visita> listvisitas = new BLL_Visita().ToList(paciente.IDPaciente);

                    foreach (Visita v in listvisitas)
                    {
                        dgvFicha.Rows.Add(new object[]
                        {
                            v.IDVisita,
                            v.objPaciente.IDPaciente,
                            v.FechaRegistro.ToString("g"),
                            v.objProfesional.objUsuario.Apellido + ", " + v.objProfesional.objUsuario.Nombre 
                        });
                    }
                }
            }
        }

        private void btnInfoPaciente_Click(object sender, EventArgs e)
        {
            mdfrmInfoPaciente mdfrmInfoPaciente = new mdfrmInfoPaciente(idpaciente, logueado.IDUsuario);
            mdfrmInfoPaciente.ShowDialog();
        }

        private void btnInfoTurno_Click(object sender, EventArgs e)
        {
            mdfrmInfoTurno mdfrmInfoTurno = new mdfrmInfoTurno(Convert.ToInt32(txbIDTurno.Text), logueado.IDUsuario);
            mdfrmInfoTurno.ShowDialog();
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

            if (agregado != 0)
            {
                int v = dgvFicha.Rows.Add(new object[]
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
                dgvFicha.Rows.Remove(dgvFicha.CurrentRow);
                pnlObservacion.Visible = false;
            }
        }

        private void btnInfoVisita_Click(object sender, EventArgs e)
        {

        }

        private void btnFinalizar_Click(object sender, EventArgs e)
        {
            Turno objTurno = new Turno()
            {
                IDTurno = Convert.ToInt32(txbIDTurno.Text),
                Estado = "Atendido"
            };

            bool confirmado = new BLL_Turno().ModificarEstado(objTurno);

            if (confirmado)
            {
                RegistrarBitacora("Paciente Atendido", 1);
                RegistrarControl("Atendido");

                pnlConsulta.Visible = false;
            }

            Visita objVis = new Visita()
            {
                Motivo = lblMotivo.Text,
                objPaciente = new Paciente()
                {
                    IDPaciente = idpaciente,
                },
                objProfesional = new Profesional()
                {
                    IDProfesional = idprofesional
                },
            };

            int agregado = new BLL_Visita().Agregar(objVis);

            if (agregado != 0)
            {
                pnlConsulta.Visible = false;
                pnlDatosTurno.Visible = false;
            }
        }

        private void dgvFicha_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            pnlObservacion.Visible = true;

            lblObservacion.Text = dgvFicha.CurrentRow.Cells["Nombre"].Value.ToString();
            txbIDObservacion.Text = dgvFicha.CurrentRow.Cells["IDObservacion"].Value.ToString();
        }

        private void dgvHistorial_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            pnlVisita.Visible = true;

            lblVisita.Text = dgvVisitas.CurrentRow.Cells["Fecha"].Value.ToString();
            txbIDVisita.Text = dgvVisitas.CurrentRow.Cells["IDVisita"].Value.ToString();
        }

        private void RegistrarBitacora(string accion, int criticidad)
        {
            Bitacora objBitacora = new Bitacora()
            {
                Accion = accion,
                Modulo = "Atencion",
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
                Paciente = lblPaciente.Text,
                Profesional = logueado.Apellido + ", " + logueado.Nombre,
                Estado = estado,
                FechaTurno = Convert.ToDateTime(lblFecha.Text),
            };

            int registrado = new BLL_Control_Turnos().Registrar(objControl);
        }

        private void GetText()
        {
            lbl1.Text = Res.Fecha_y_Hora_;
            lbl2.Text = Res.Paciente_;
            lbl3.Text = Res.Motivo_;
            lbl4.Text = Res.Ficha_Medica;
            lbl5.Text = Res.Seleccionado_;
            lbl6.Text = Res.Historial_de_Visitas;
            lbl7.Text = Res.Seleccionado_;
            lbl8.Text = Res.Modificar_datos_de_la_Ficha_Medica;
            lbl9.Text = Res.Altura;
            lbl10.Text = Res.Peso;
            lbl11.Text = Res.Tipo_de_Sangre;
            lbl12.Text = Res.Observacion;
            lbl13.Text = Res.Nombre_de_la_observacion;

            btnTurno.Text = Res.Seleccionar_Turno;
            btnInfoPaciente.Text = Res.Ver_Paciente;
            btnInfoTurno.Text = Res.Ver_Turno;
            btnEliminarObservacion.Text = Res.Eliminar_Observacion;
            btnInfoVisita.Text = Res.Ver_Informacion;
            btnAgregarObservacion.Text = Res.Agregar_Observacion;
            btnOrden.Text = Res.Crear_Orden;
            btnFinalizar.Text = Res.Finalizar_Consulta;

            dgvFicha.Columns["Tipo"].HeaderText = Res.Tipo;
            dgvFicha.Columns["Nombre"].HeaderText = Res.Nombre;
            dgvVisitas.Columns["Fecha"].HeaderText = Res.Fecha_Hora;
            dgvVisitas.Columns["Profesional"].HeaderText = Res.Profesional;
        }
    }
}
