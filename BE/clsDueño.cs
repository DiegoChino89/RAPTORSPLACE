using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public  class clsDueño : clsPersonas
    {
		private int idDueno;

		public int IdDueno
		{
			get { return idDueno; }
			set { idDueno = value; }
		}
		private int ganancias;

		public int Ganancias
		{
			get { return ganancias; }
			set { ganancias = value; }
		}
		private int porcentajeVentas;

		public int PorcentajeVentas
		{
			get { return porcentajeVentas; }
			set { porcentajeVentas = value; }
		}

	}
}
