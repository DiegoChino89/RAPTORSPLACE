using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class clsPersonas
    {
		private int dni;

		public int Dni
		{
			get { return dni; }
			set { dni = value; }
		}
		private string nombre;

		public string Nombre
		{
			get { return nombre; }
			set { nombre = value; }
		}
		private string apelllido;

		public string Apellido
		{
			get { return apelllido; }
			set { apelllido = value; }
		}

	}
}
