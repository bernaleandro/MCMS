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
    public partial class frmDatosCentro : Form
    {
        private frmMenu2 bar;
        int id;

        public frmDatosCentro(frmMenu2 direccion, int id)
        {
            bar = direccion;
            this.id = id;

            InitializeComponent();
        }

        private void frmDatosCentro_Load(object sender, EventArgs e)
        {
            Manager manager = new BLL_Manager().ToList().Where(m => m.objUsuario.IDUsuario == id).FirstOrDefault();

            System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(manager.objIdioma.CultureInfo);
            GetText();

            Centro datos = new BLL_Centro().Datos();

            txbNombre.Text = datos.Nombre;
            txbTelefono.Text = datos.Telefono;
            txbEmail.Text = datos.Correo;
            lblDirector.Text = datos.Director;

            // Separo la variable Direccion en Calle y Localidad
            string direccion = datos.Direccion.ToString();
            string[] partesDireccion = direccion.Split(',');

            txbCalle.Text = partesDireccion[0].Trim();
            txbLocalidad.Text = partesDireccion[1].Trim();
        }

        private void btnDirector_Click(object sender, EventArgs e)
        {
            using (var modal = new mdfrmProfesionales(id))
            {
                var result = modal.ShowDialog();

                if (result == DialogResult.OK)
                {
                    lblDirector.Text = modal.propProf.objUsuario.Apellido.ToString() + ", " + modal.propProf.objUsuario.Nombre.ToString();
                }
            }
        }

        private void btnAplicar_Click(object sender, EventArgs e)
        {
            Centro centro = new Centro()
            {
                Nombre = txbNombre.Text,
                Telefono = txbTelefono.Text,
                Correo = txbEmail.Text,
                Direccion = txbCalle.Text + ", " + txbLocalidad.Text,
                Director = lblDirector.Text,
            };

            bool respuesta = new BLL_Centro().Modificar(centro);

            if (respuesta)
            {
               icoOK.Visible = true;
            }
        }

        private void icoOK_Click(object sender, EventArgs e)
        {
            icoOK.Visible = false;
        }

        private void GetText()
        {
            lbl1.Text = Res.Nombre_del_centro;
            lbl2.Text = Res.Calle_y_Numero;
            lbl3.Text = Res.Localidad;
            lbl4.Text = Res.Correo_Electronico;
            lbl5.Text = Res.Numero_de_Telefono;
            lbl6.Text = Res.Director_;

            btnDirector.Text = Res.Seleccionar_Director;
            btnAplicar.Text = Res.Aplicar_Datos;

            ttpListo.SetToolTip(icoOK, Res.CENTROok);
        }
    }
}
