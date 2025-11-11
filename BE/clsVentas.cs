using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class clsVentas
    {
		private int idVenta;

		public int IdVenta
		{
			get { return idVenta; }
			set { idVenta = value; }
		}
		private int dniComprador;

		public int DniComprador
		{
			get { return dniComprador; }
			set { dniComprador = value; }
		}
		private int dniVendedor;

		public int DniVendedor
		{
			get { return dniVendedor; }
			set { dniVendedor = value; }
		}
		private int idStock;

		public int IdStock
		{
			get { return idStock; }
			set { idStock = value; }
		}
		private int cantidad;

		public int Cantidad
		{
			get { return cantidad; }
			set { cantidad = value; }
		}
		private int idMoneda;

		public int IdMoneda
		{
			get { return idMoneda; }
			set { idMoneda = value; }
		}

	}
}
