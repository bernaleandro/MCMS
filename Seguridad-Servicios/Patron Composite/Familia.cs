using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seguridad_Servicios.Patron_Composite
{
    public class Familia : Componente
    {
        private List<Componente> _childs;

        public Familia()
        {
            _childs = new List<Componente>();
        }

        public override List<Componente> Childs
        {
            get
            {
                return _childs;
            }
        }

        public override void AddChild(Componente c)
        {
            _childs.Add(c);
        }

        public override void ClearChilds()
        {
            _childs = new List<Componente>();
        }

        public override void RemoveChild(Componente c)
        {
            _childs.Remove(c);
        }
    }
}
