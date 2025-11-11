using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class clsProducto : clsCategoria
    {
		private int idProducto;

		public int IdProducto
		{
			get { return idProducto; }
			set { idProducto = value; }
		}
		private string nombreProducto;

		public string NombreProducto
		{
			get { return nombreProducto; }
			set { nombreProducto = value; }
		}
		private string descripcion;

		public string Descripcion
		{
			get { return descripcion; }
			set { descripcion = value; }
		}
		private string caracteristicas;

		public string Caracteristicas
		{
			get { return caracteristicas; }
			set { caracteristicas = value; }
		}
		private int idPrecio;

		public int IdPrecio
		{
			get { return idPrecio; }
			set { idPrecio = value; }
		}

	}
}
