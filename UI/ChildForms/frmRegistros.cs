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

namespace UI.ChildForms
{
    public partial class frmRegistros : Form
    {
        int id;
        private frmMenu2 bar;

        public frmRegistros(frmMenu2 direccion, int id)
        {
            this.id = id;
            bar = direccion;

            InitializeComponent();
        }

        private void frmMovimientos_Load(object sender, EventArgs e)
        {

        }

        private void btnBitacora_Click(object sender, EventArgs e)
        {
            DefaultButtonColor();

            btnBitacora.BackColor = ColorTranslator.FromHtml("#CFEDEF");
            btnBitacora.IconColor = ColorTranslator.FromHtml("#0A0A0A");

            OpenChildForm(new frmBitacora(id));

            string direccion = Res.DIRECCION_Reg__Bitacora;

            bar.ModificarDireccion(direccion);
        }

        private void btnControl_Click(object sender, EventArgs e)
        {
            DefaultButtonColor();

            btnControl.BackColor = ColorTranslator.FromHtml("#CFEDEF");
            btnControl.IconColor = ColorTranslator.FromHtml("#0A0A0A");

            OpenChildForm(new frmControlCambios(id));

            string direccion = Res.DIRECCION_Reg__Control;

            bar.ModificarDireccion(direccion);
        }

        private void btnRespaldos_Click(object sender, EventArgs e)
        {
            DefaultButtonColor();

            btnRespaldos.BackColor = ColorTranslator.FromHtml("#CFEDEF");
            btnRespaldos.IconColor = ColorTranslator.FromHtml("#0A0A0A");

            OpenChildForm(new frmRespaldos());

            string direccion = Res.DIRECCION_Reg__Respaldos;

            bar.ModificarDireccion(direccion);
        }

        private void DefaultButtonColor()
        {
            btnBitacora.BackColor = ColorTranslator.FromHtml("#0F0F0F");
            btnBitacora.IconColor = Color.Gray;

            btnControl.BackColor = ColorTranslator.FromHtml("#0F0F0F");
            btnControl.IconColor = Color.Gray;

            btnRespaldos.BackColor = ColorTranslator.FromHtml("#0F0F0F");
            btnRespaldos.IconColor = Color.Gray;
        }

        private static Form activeForm = null; // Variable de caracter Form que verifica el subformulario activo en el formulario

        // Abrir subformulario
        private void OpenChildForm(Form childForm)
        {
            if (activeForm != null)
            {
                activeForm.Close();
            }

            activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            pnlChildForm.Controls.Add(childForm);
            pnlChildForm.Tag = childForm;

            childForm.BringToFront();
            childForm.Show();
        }
    }
}
