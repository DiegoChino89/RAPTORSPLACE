using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class clsCategoria
    {
		private int idCategoria;

		public int IdCategoria
        {
			get { return idCategoria; }
			set { idCategoria = value; }
		}
		private string nombreCategoria;

		public string NombreCategoria
		{
			get { return nombreCategoria; }
			set { nombreCategoria = value; }
		}

	}
}
