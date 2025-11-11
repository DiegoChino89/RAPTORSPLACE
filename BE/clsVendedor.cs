using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class clsVendedor:clsPersonas
    {
        private int idVendedor;

        public int IdVendedor
        {
            get { return idVendedor; }
            set { idVendedor = value; }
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
