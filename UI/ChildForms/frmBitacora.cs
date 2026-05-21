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
    public partial class frmBitacora : Form
    {
        int id;

        public frmBitacora(int id)
        {
            this.id = id;

            InitializeComponent();
        }

        private void frmBitacora_Load(object sender, EventArgs e)
        {
            List<Bitacora> listBitacora = new BLL_Bitacora().ToList();

            foreach (Bitacora b in listBitacora)
            {
                string descripcion = EscribirAccion(b.Accion);
                string criticidad;

                if (b.Criticidad == 1)
                {
                    criticidad = "Baja"; 
                }

                else if (b.Criticidad == 2)
                {
                    criticidad = "Media";
                }

                else
                {
                    criticidad = "Alta";
                }

                dgvDatos.Rows.Add(new object[]
                {
                    b.objUsuario.IDUsuario,
                    b.FechaRegistro.ToString("G"),
                    Res.El_usuario + " " + b.objUsuario.Apellido + ", " + b.objUsuario.Nombre + " " + descripcion,
                    b.objUsuario.Apellido + ", " + b.objUsuario.Nombre,
                    b.Modulo,
                    b.Accion,
                    criticidad,
                });
            }
        }

        private string EscribirAccion(string accion)
        {
            string descripcion = string.Empty;

            // MODULO LOGIN

            if (accion == "Usuario Logueado")
            {
                descripcion = Res.BITACORA_Login;
            }

            else if (accion == "Usuario Bloqueado")
            {
                descripcion = Res.BITACORA_Bloqueado;
            }

            // MODULO MENU

            else if (accion == "Logout")
            {
                descripcion = Res.BITACORA_Logout;
            }

            // MODULO AGENDA

            else if (accion == "Confirmar Turno")
            {
                descripcion = Res.BITACORA_Turno_Con;
            }

            else if (accion == "Eliminar Turno")
            {
                descripcion = Res.BITACORA_Turno_Eli;
            }

            else if (accion == "Cancelar Turno")
            {
                descripcion = Res.BITACORA_Turno_Can;
            }

            // MODULO ATENCION

            else if (accion == "Paciente Atendido")
            {
                descripcion = Res.BITACORA_Pac_Atendido;
            }

            // MODULO CAMBIAR CONTRASEÑA

            else if (accion == "Cambiar Contraseña")
            {
                descripcion = Res.BITACORA_Cam_Clave;
            }

            // MODULO CREAR TURNO

            else if (accion == "Crear Turno")
            {
                descripcion = Res.BITACORA_Crear_Turno;
            }

            // MODULO PACIENTES

            else if (accion == "Registrar Paciente")
            {
                descripcion = Res.BITACORA_Reg_Pac;
            }

            else if (accion == "Modificar Paciente")
            {
                descripcion = Res.BITACORA_Mod_Pac;
            }

            else if (accion == "Eliminar Paciente")
            {
                descripcion = Res.BITACORA_Eli_Pac;
            }

            // MODULO PROFESIONALES

            else if (accion == "Modificar Profesional")
            {
                descripcion = Res.BITACORA_Mod_Prof;
            }

            // MODULO ROLES Y ACCESIBILIDAD

            else if (accion == "Crear Rol")
            {
                descripcion = Res.BITACORA_Crear_Rol;
            }

            else if (accion == "Eliminar Rol")
            {
                descripcion = Res.BITACORA_Eli_Rol;
            }

            // MODULO USUARIOS

            else if (accion == "Crear Usuario")
            {
                descripcion = Res.BITACORA_Crear_Usu;
            }

            else if (accion == "Modificar Usuario")
            {
                descripcion = Res.BITACORA_Mod_Usu;
            }

            else if (accion == "Eliminar Usuario")
            {
                descripcion = Res.BITACORA_Eli_Usu;
            }

            else if (accion == "Registrar Profesional")
            {
                descripcion = Res.BITACORA_Reg_Prof;
            }

            else if (accion == "Eliminar Profesional")
            {
                descripcion = Res.BITACORA_Eli_Prof;
            }

            return descripcion;
        }
    }
}
