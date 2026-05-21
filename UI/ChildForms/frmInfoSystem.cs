using BE;
using BLL;
using FontAwesome.Sharp;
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
    public partial class frmInfoSystem : Form
    {
        int id;

        public frmInfoSystem(int id)
        {
            this.id = id;

            InitializeComponent();
        }

        private void frmInfoSystem_Load(object sender, EventArgs e)
        {
            Manager manager = new BLL_Manager().ToList().Where(m => m.objUsuario.IDUsuario == id).FirstOrDefault();

            System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(manager.objIdioma.CultureInfo);
            GetText();
        }

        private void GetText()
        {
            lbl1.Text = Res.ACERCA_DE;
        }
    }
}
