using BE;
using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class logicaPrecios:IBLL<BE.clsPrecios>
    {
        IDal<BE.clsPrecios> mapper = new mapPrecios();
        public int Agregar(BE.clsPrecios precios)
        {
            int fa = 0;
            fa = mapper.Agregar(precios);
            return fa;
        }
        public int Editar(BE.clsPrecios precios)
        {
            int fa = 0;
            fa= mapper.Editar(precios);
            return fa;
        }
        public int Eliminar(BE.clsPrecios precios)
        {
            int fa= 0;
            fa=mapper.Eliminar(precios); return fa;
        }
        public List<BE.clsPrecios>Listar()
        {
            List<BE.clsPrecios> precios = mapper.Listar();
            return precios;
        }
        public bool validate()
        {
            throw new NotImplementedException();
        }
    }
}
