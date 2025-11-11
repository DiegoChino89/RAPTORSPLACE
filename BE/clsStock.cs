using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class clsStock :clsProducto
    {
		private int idStock;

		public int IdStock
		{
			get { return idStock; }
			set { idStock = value; }
		}
		private int catidadIngreso;

		public int CantidadIngreso
		{
			get { return catidadIngreso; }
			set { catidadIngreso = value; }
		}
		private int cantidadSalida;

		public int CantidadSalida
		{
			get { return cantidadSalida; }
			set { cantidadSalida = value; }
		}

		private DateTime ingreso;

		public DateTime Ingreso
		{
			get { return ingreso; }
			set { ingreso = value; }
		}
		private DateTime salida;

		public DateTime Salida
		{
			get { return salida; }
			set { salida = value; }
		}
		private int idPrecio;

		public int IdpRECIO
		{
			get { return idPrecio; }
			set { idPrecio = value; }
		}

	}
}
