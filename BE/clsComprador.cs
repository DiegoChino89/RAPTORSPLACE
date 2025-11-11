using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class clsComprador : clsPersonas
    {
		private int idComprador;

		public int IdComprador
		{
			get { return idComprador; }
			set { idComprador = value; }
		}

		private DateTime fechaAlta;

		public DateTime FechaAlta
		{
			get { return fechaAlta; }
			set { fechaAlta = value; }
		}
		private int cantidadCompras;

		public int CantidadCompras
		{
			get { return cantidadCompras; }
			set { cantidadCompras = value; }
		}

	}
}
