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

namespace UI.ChildForms
{
    public partial class frmControlCambios : Form
    {
        int id;

        public frmControlCambios(int id)
        {
            this.id = id;

            InitializeComponent();
        }

        private void frmControlCambios_Load(object sender, EventArgs e)
        {
            List<Control_Turnos> listControl_Turnos = new BLL_Control_Turnos().ToList();

            foreach (Control_Turnos ct in listControl_Turnos)
            {
                string descripcion;

                if(ct.Estado == "Eliminado")
                {
                    descripcion = Res.CAMBIOS_Eli;
                }

                else
                {
                    string cambio = EscribirCambio(ct.Estado);
                    descripcion = Res.El_paciente + " " + ct.Paciente + " " + cambio;
                }

                dgvDatos.Rows.Add(new object[]
                {
                    ct.IDTurno,
                    ct.FechaRegistro.ToString("G"),
                    descripcion,
                    ct.FechaTurno.ToString("G"),
                    ct.Paciente,
                    ct.Profesional,
                    ct.Estado,
                });
            }
        }

        private string EscribirCambio(string estado)
        {
            string cambio = string.Empty;

            if (estado == "Solicitado")
            {
                cambio = Res.CAMBIOS_Sol;
            }

            else if (estado == "Cancelado")
            {
                cambio = Res.CAMBIOS_Can;
            }

            else if (estado == "Atendido")
            {
                cambio = Res.CAMBIOS_Ate;
            }

            return cambio;
        }
    }
}
