using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UI.ModalForms
{
    public partial class mdfrmError : Form
    {
        Exception ex;

        public mdfrmError(Exception ex)
        {
            this.ex = ex;

            InitializeComponent();
        }

        private void mdfrmError_Load(object sender, EventArgs e)
        {
            txbError.Text = ex.ToString();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
