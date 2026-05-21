using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seguridad_Servicios.Patron_Composite
{
    public class Patente : Componente
    {
        public override List<Componente> Childs
        {
            get
            {
                return new List<Componente>();
            }
        }

        public override void AddChild(Componente c)
        {
            
        }

        public override void ClearChilds()
        {
            
        }

        public override void RemoveChild(Componente c)
        {
            
        }
    }
}
