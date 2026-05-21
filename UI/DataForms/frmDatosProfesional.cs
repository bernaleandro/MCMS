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

namespace UI
{
    public partial class frmDatosProfesional : Form
    {
        private static Profesional profesional;
        int id;

        public frmDatosProfesional(Profesional seleccionado, int id)
        {
            profesional = seleccionado;
            this.id = id;

            InitializeComponent();
        }

        private void frmDatosProfesional_Load(object sender, EventArgs e)
        {
            Manager manager = new BLL_Manager().ToList().Where(m => m.objUsuario.IDUsuario == id).FirstOrDefault();

            System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(manager.objIdioma.CultureInfo);
            GetText();

            lblProfesional.Text = profesional.objUsuario.Apellido + ", " + profesional.objUsuario.Nombre;
            txbID.Text = profesional.IDProfesional.ToString();
            cmbEspecialidad.SelectedItem = profesional.Especialidad;

            string[] partesMatricula = profesional.Matricula.Split('-');

            cmbMatricula.Text = partesMatricula[0].Trim();
            txbMatricula.Text = partesMatricula[1].Trim();        
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            Profesional objprofesional = DatosProfesional();

            // Verificamos que no exista otro profesional con la misma matricula
            Profesional existente = new BLL_Profesional().ToList().Where(p => p.Matricula == objprofesional.Matricula && p.IDProfesional != objprofesional.IDProfesional).FirstOrDefault();

            if (existente == null)
            {
                // Modificamos el profesional
                bool editar = new BLL_Profesional().ModificarProfesional(objprofesional);

                if (editar != false)
                {
                    RegistrarBitacora("Modificar Profesional", 2);

                    this.Close();
                }
            }

            else
            {
                icoError.Visible = true;
            }
        }

        private void txbConsultorio_TextChanged(object sender, EventArgs e)
        {
            Profesional existente = new BLL_Profesional().ToList().Where(p => p.Consultorio == txbConsultorio.Text).FirstOrDefault();

            if(existente != null)
            {
                lblTomado.Visible = true;
            }

            else
            {
                lblTomado.Visible = false;
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public Profesional DatosProfesional()
        {
            Profesional objprofesional = new Profesional()
            {
                IDProfesional = Convert.ToInt32(txbID.Text),
                Especialidad = cmbEspecialidad.Text,
                Consultorio = txbConsultorio.Text,
                Matricula = cmbMatricula.Text + "-" + txbMatricula.Text,
            };

            return objprofesional;
        }

        private void RegistrarBitacora(string accion, int criticidad)
        {
            Bitacora objBitacora = new Bitacora()
            {
                Accion = accion,
                Modulo = "Profesionales",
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
            lbl1.Text = Res.Modificando_datos_de;
            lbl2.Text = Res.Especialidad;
            lbl3.Text = Res.Consultorio;
            lbl4.Text = Res.Numero_de_Matricula;
            lblTomado.Text = Res.Este_consultorio_ya_tiene_un_profesional;

            btnModificar.Text = Res.Modificar_Profesional;
            btnSalir.Text = Res.Cancelar_modificacion;

            ttpGlobo.SetToolTip(icoError, Res.DATPROerror1);
        }
    }
}
