using DAL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class logicaVentas:IBLL<BE.clsVentas>
    {
        IDal<BE.clsVentas> mapper = new mapVentas();
        public int Agregar(BE.clsVentas ventas)
        {
            int fa = 0;
            fa=mapper.Agregar(ventas);
            return fa;
        }
        public int Editar(BE.clsVentas ventas)
        {
            int fa = 0;
            fa=mapper.Editar(ventas);
            return fa;
        }
        public int Eliminar(BE.clsVentas ventas)
        {
            int fa = 0;
            fa=mapper.Eliminar(ventas);
            return fa;
        }
        public List<BE.clsVentas>Listar()
        {
            List<BE.clsVentas> ventas = mapper.Listar();
            return ventas;
        }
        public bool validate()
        {
            throw new NotImplementedException();
        }
    }
}
