using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class clsLogin
    {
		private int idLogin;

		public int IdLogin
        {
			get { return idLogin; }
			set { idLogin = value; }
		}
		private string usuario;

		public string Usuario	
		{
			get { return usuario; }
			set { usuario = value; }
		}
		private string contraseña;

		public string Contraseña
		{
			get { return contraseña; }
			set { contraseña = value; }
		}
		private int intentos;

		public int Intentos
		{
			get { return intentos; }
			set { intentos = value; }
		}

	}
}
