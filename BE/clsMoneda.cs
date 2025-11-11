using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class clsMoneda
    {
		private int idMoneda;

		public int IdMoneda
		{
			get { return idMoneda; }
			set { idMoneda = value; }
		}
		private string nombre;

		public string Nombre
		{
			get { return nombre; }
			set { nombre = value; }
		}
		private int valorEnDolares;

		public int ValorEnDolares
		{
			get { return valorEnDolares; }
			set { valorEnDolares = value; }
		}
		private int valor;

		public int Valor
		{
			get { return valor; }
			set { valor = value; }
		}

	}
}
