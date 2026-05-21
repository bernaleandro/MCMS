using BE;
using BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UI.CultureInfo;
using UI.ModalForms;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;
using iTextSharp.tool.xml;

namespace UI
{
    public partial class frmCrearTurno : Form
    {
        int id;
        DateTime fecha;
        public frmCrearTurno(int id)
        {
            this.id = id;

            InitializeComponent();
        }

        private void frmCrearTurno_Load(object sender, EventArgs e)
        {
            Manager manager = new BLL_Manager().ToList().Where(m => m.objUsuario.IDUsuario == id).FirstOrDefault();

            System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(manager.objIdioma.CultureInfo);
            GetText();
        }

        private void btnPaciente_Click(object sender, EventArgs e)
        {
            using (var modal = new mdfrmPacientes(id))
            {
                var result = modal.ShowDialog();

                if (result == DialogResult.OK)
                {
                    pnlDatosPaciente.Visible = true;

                    txbIDPaciente.Text = modal.propPaciente.IDPaciente.ToString();
                    lblPaciente.Text = modal.propPaciente.Apellido + ", " + modal.propPaciente.Nombre;
                    lblDocumentoPaciente.Text = modal.propPaciente.Documento;
                    lblSexoPaciente.Text = modal.propPaciente.Sexo;
                    lblCorreoPaciente.Text = modal.propPaciente.Email;
                    lblTelefonoPaciente.Text = modal.propPaciente.Telefono;
                    lblObraSocial.Text = modal.propPaciente.ObraSocial;
                }
            }

            if(lblObraSocial.Text == "Sin Obra Social")
            {
                rbnObraSocial.Enabled = false;
            }

            else
            {
                rbnObraSocial.Enabled = true;
            }
        }

        private void btnProfesional_Click(object sender, EventArgs e)
        {
            using (var modal = new mdfrmProfesionales(id))
            {
                var result = modal.ShowDialog();

                if (result == DialogResult.OK)
                {
                    pnlDatosProfesional.Visible = true;

                    txbIDProfesional.Text = modal.propProf.IDProfesional.ToString();
                    lblProfesional.Text = modal.propProf.objUsuario.Apellido + ", " + modal.propProf.objUsuario.Nombre;
                    lblDocumentoProfesional.Text = modal.propProf.objUsuario.Documento;
                    lblSexoProfesional.Text = modal.propProf.objUsuario.Sexo;
                    lblCorreoProfesional.Text = modal.propProf.objUsuario.Email;
                    lblTelefonoProfesional.Text = modal.propProf.objUsuario.Telefono;
                    lblEspecialidad.Text = modal.propProf.Especialidad;
                    lblConsultorio.Text = modal.propProf.Consultorio;
                }
            }
        }

        private void cmbMes_SelectedIndexChanged(object sender, EventArgs e)
        {
            int d;

            if(cmbMes.SelectedIndex == 3
                || cmbMes.SelectedIndex == 5
                || cmbMes.SelectedIndex == 8
                || cmbMes.SelectedIndex == 10)
            {
                d = 30;

                Dias(d);
            }

            else if(cmbMes.SelectedIndex == 1)
            {
                d = 24;

                Dias(d);
            }

            else
            {
                d = 31;

                Dias(d);
            }
        }

        string atencion;

        private void rbnParticular_CheckedChanged(object sender, EventArgs e)
        {
            pnlValor.Visible = true;
            rbnParticular.BackColor = ColorTranslator.FromHtml("#0F0F0F");

            atencion = "Particular";
        }

        private void rdbObraSocial_CheckedChanged(object sender, EventArgs e)
        {
            pnlValor.Visible = false;
            rbnParticular.BackColor = ColorTranslator.FromHtml("#0A0A0A");

            atencion = "Obra Social";
        }

        private void btnCrearTurno_Click(object sender, EventArgs e)
        {
            // Sacamos la fecha del turno
            int mes = cmbMes.SelectedIndex + 1;
            int dia = Convert.ToInt32(cmbDia.Text);
            int año = Convert.ToInt32(cmbYear.Text);

            // Sacamos el horario del turno
            int hora = Convert.ToInt32(cmbHora.Text);
            int minutos = Convert.ToInt32(cmbMinutos.Text);

            fecha = new DateTime(año, mes, dia, hora, minutos, 0);

            Turno turno_existente = new BLL_Turno().ToList().Where
            (
                t => (t.Fecha == fecha && t.Estado != "Cancelado") && 
                (
                    t.objProfesional.IDProfesional == Convert.ToInt32(txbIDProfesional.Text) || t.objProfesional.Consultorio == lblConsultorio.Text
                )
            ).FirstOrDefault();

            if(turno_existente == null)
            {
                decimal valor;

                if (atencion == "Obra Social")
                {
                    valor = 0;
                }

                else
                {
                    valor = Convert.ToDecimal(txbValor.Text);
                }

                Turno objTurno = new Turno()
                {
                    Motivo = txbMotivo.Text,
                    Fecha = fecha,
                    Precio = valor,
                    Atencion = atencion,
                    Estado = "Solicitado",
                    objProfesional = new Profesional()
                    {
                        IDProfesional = Convert.ToInt32(txbIDProfesional.Text),
                        Especialidad = lblEspecialidad.Text,
                    },
                    objPaciente = new Paciente()
                    {
                        IDPaciente = Convert.ToInt32(txbIDPaciente.Text),
                        ObraSocial = lblObraSocial.Text,
                    }
                };

                string profesional = lblProfesional.Text;
                string paciente = lblPaciente.Text;

                using (var modal = new mdfrmConfirmacionTurno(objTurno, profesional, paciente, id))
                {
                    var result = modal.ShowDialog();

                    if (result == DialogResult.OK)
                    {
                        int newid = new BLL_Turno().Crear(objTurno);

                        if (newid != 0)
                        {
                            string html_text = Properties.Resources.PlantillaTurno.ToString();

                            Centro negocio = new BLL_Centro().Datos();

                            html_text = html_text.Replace("@Centro", negocio.Nombre.ToUpper());
                            html_text = html_text.Replace("@Direccion", negocio.Direccion);
                            html_text = html_text.Replace("@Telefono", negocio.Telefono);
                            html_text = html_text.Replace("@Correo", negocio.Correo);

                            html_text = html_text.Replace("@IDTurno", newid.ToString());
                            html_text = html_text.Replace("@Fecha", fecha.ToString("F"));
                            html_text = html_text.Replace("@Paciente", paciente);
                            html_text = html_text.Replace("@Profesional", profesional);
                            html_text = html_text.Replace("@Especialidad", lblEspecialidad.Text);

                            SaveFileDialog file = new SaveFileDialog();
                            file.FileName = string.Format("Turno_{0}.pdf", newid.ToString());
                            file.Filter = "Archivos PDF|*.pdf";
                            
                            if (file.ShowDialog() == DialogResult.OK)
                            {
                                using(FileStream FS = new FileStream(file.FileName, FileMode.Create))
                                {
                                    Document pdf = new Document(PageSize.A4,25,25,25,25);

                                    PdfWriter writer = PdfWriter.GetInstance(pdf, FS);
                                    pdf.Open();

                                    using (StringReader SR = new StringReader(html_text))
                                    {
                                        XMLWorkerHelper.GetInstance().ParseXHtml(writer, pdf, SR);
                                    }

                                    pdf.Close();
                                    FS.Close();                              
                                }
                            }

                            RegistrarBitacora("Crear Turno", 2);
                            RegistrarControl("Solicitado");

                            Clean();
                        }
                    }
                }
            }

            else
            {
                pnlError.Visible = true;
            }       
        }

        private void btnFichaMedica_Click(object sender, EventArgs e)
        {
            int idpaciente = Convert.ToInt32(txbIDPaciente.Text);
            string nombrepaciente = lblPaciente.Text;

            mdfrmFichaMedica frmFichaMedica = new mdfrmFichaMedica(idpaciente, nombrepaciente, id);
            frmFichaMedica.ShowDialog();
        }

        private void Dias(int d)
        {    
            cmbDia.Items.Clear();

            for (int i = 1; i <= d; i++)
            {
                cmbDia.Items.Add(i);
            }
        }

        private void Clean()
        {
            pnlDatosPaciente.Visible = false;
            pnlDatosProfesional.Visible = false;
            pnlError.Visible = false;
            cmbDia.Items.Clear();
            cmbMes.Items.Clear();
            cmbYear.Items.Clear();
            cmbHora.Items.Clear();
            cmbMinutos.Items.Clear();
            txbMotivo.Text = "";
            txbValor.Text = "";
            rbnParticular.Checked = true;
        }
        private void RegistrarBitacora(string accion, int criticidad)
        {
            Bitacora objBitacora = new Bitacora()
            {
                Accion = accion,
                Modulo = "Crear Turno",
                Criticidad = criticidad,
                objUsuario = new Usuario()
                {
                    IDUsuario = id
                }
            };

            int registrado = new BLL_Bitacora().Registrar(objBitacora);
        }

        private void RegistrarControl(string estado) // Control de Cambios
        {
            Control_Turnos objControl = new Control_Turnos()
            {
                Paciente = lblPaciente.Text,
                Profesional = lblProfesional.Text,
                Estado = estado,
                FechaTurno = fecha,
            };

            int registrado = new BLL_Control_Turnos().Registrar(objControl);
        }

        public void GetText()
        {
            lbl1.Text = Res.Apellido_y_Nombre_;
            lbl2.Text = Res.Documento_;
            lbl3.Text = Res.Sexo_;
            lbl4.Text = Res.Correo_Electronico_;
            lbl5.Text = Res.Numero_de_Telefono_;
            lbl6.Text = Res.Obra_Social_;
            lbl7.Text = Res.Apellido_y_Nombre_;
            lbl8.Text = Res.Documento_;
            lbl9.Text = Res.Sexo_;
            lbl10.Text = Res.Correo_Electronico_;
            lbl11.Text = Res.Numero_de_Telefono_;
            lbl12.Text = Res.Especialidad_;
            lbl13.Text = Res.Consultorio_;
            lbl14.Text = Res.Fecha_del_turno;
            lbl15.Text = Res.Mes;
            lbl16.Text = Res.Dia;
            lbl17.Text = Res.Año;
            lbl18.Text = Res.Horario_del_turno;
            lbl19.Text = Res.Hora;
            lbl20.Text = Res.Minutos;
            lbl21.Text = Res.CREARTURNOerror1;
            lbl22.Text = Res.Motivo_de_consulta;
            lbl23.Text = Res.Valor;

            btnPaciente.Text = Res.Seleccionar_Paciente;
            btnProfesional.Text = Res.Seleccionar_Profesional;
            btnFichaMedica.Text = Res.Ver_Ficha_Medica;
            btnCrearTurno.Text = Res.Crear_Turno;

            rbnObraSocial.Text = Res.Atencion_por_Obra_Social;
            rbnParticular.Text = Res.Atencion_particular;
        }
    }
}
