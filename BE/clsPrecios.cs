using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public  class clsPrecios : clsProducto
    {
		private DateTime fechaPrecio;

		public DateTime FechaPrecio
		{
			get { return fechaPrecio; }
			set { fechaPrecio = value; }
		}
		private int idMoneda;

		public int IdMoneda
        {
			get { return idMoneda; }
			set { idMoneda = value; }
		}
		private int precio;

		public int Precio
		{
			get { return precio; }
			set { precio = value; }
		}

	}
}
