using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seguridad_Servicios.Patron_Composite
{
    public abstract class Componente
    {
        public string Nombre { get; set; }
        public int ID { get; set; }
        public string Descripcion { get; set; }
        public abstract List<Componente> Childs { get; }
        public abstract void AddChild(Componente c);
        public abstract void RemoveChild(Componente c);
        public abstract void ClearChilds();
        public TipoPermiso Permiso { get; set; }
        public override string ToString()
        {
            return Nombre;
        }
    }
}
