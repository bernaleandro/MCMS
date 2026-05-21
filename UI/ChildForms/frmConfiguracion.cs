using BE;
using UI.CultureInfo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLL;
using UI.Utilities;

namespace UI.ChildForms
{
    public partial class frmConfiguracion : Form
    {
        private static Usuario logueado;
        private frmMenu2 menu;

        public frmConfiguracion(frmMenu2 menu, Usuario ingreso)
        {
            logueado = ingreso;
            this.menu = menu;

            InitializeComponent();
        }

        private void frmConfiguracion_Load(object sender, EventArgs e)
        {
            Manager manager = new BLL_Manager().ToList().Where(m => m.objUsuario.IDUsuario == logueado.IDUsuario).FirstOrDefault();

            System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(manager.objIdioma.CultureInfo);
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
            cmbIdioma.SelectedIndex = manager.objIdioma.IDIdioma - 1;
        }

        private void cmbIdioma_SelectionChangeCommitted(object sender, EventArgs e)
        {
            Manager objmanager = new Manager()
            {
                objUsuario = new Usuario()
                {
                    IDUsuario = logueado.IDUsuario,
                },
                objIdioma = new Idioma()
                {
                    IDIdioma = Convert.ToInt32(((OpcionCombo)cmbIdioma.SelectedItem).Valor)
                },
            };

            bool modificado = new BLL_Manager().Cambiar(objmanager);

            if (modificado)
            {
                Manager manager = new BLL_Manager().ToList().Where(m => m.objUsuario.IDUsuario == logueado.IDUsuario).FirstOrDefault();

                System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(manager.objIdioma.CultureInfo);
                GetText();
                menu.GetText();
            }     
        }

        private void GetText()
        {
            lbl1.Text = Res.Opciones_de_Usuario;
            lbl2.Text = Res.Opciones_de_Idioma;
            lbl3.Text = Res.Seleccionar_Idioma;

            btnModificar.Text = Res.Ir_a_modificacion_de_usuario;       
        }
    }
}
