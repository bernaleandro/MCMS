using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class SessionManager
    {
		private int _IDSession;

		public int IDSession
		{
			get { return _IDSession; }
			set { _IDSession = value; }
		}

		private Usuario _objUsuario;

		public Usuario objUsuario
		{
			get { return _objUsuario; }
			set { _objUsuario = value; }
		}


		private DateTime _StartSession;

		public DateTime StartSession
		{
			get { return _StartSession; }
			set { _StartSession = value; }
		}

		private DateTime _EndSession;

		public DateTime EndSession
		{
			get { return _EndSession; }
			set { _EndSession = value; }
		}

		private bool _Status;

		public bool Status
		{
			get { return _Status; }
			set { _Status = value; }
		}

	}
}
