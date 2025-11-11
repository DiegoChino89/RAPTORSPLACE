using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class logicaGanancias: IBLL<BE.clsGanancias>
    {
        IDal<BE.clsGanancias> mapper = new mapGanancias();
        public int Agregar(BE.clsGanancias ganancias)
        {
            int fa = 0;
            fa=mapper.Agregar(ganancias);
            return fa;
        }
        public int Editar(BE.clsGanancias ganancias)
        {
            int fa = 0;
            fa=mapper.Editar(ganancias);
            return fa;
        }
        public int Eliminar(BE.clsGanancias ganacias)
        {
            int fa = 0;
            fa= mapper.Eliminar(ganacias);
            return fa;
        }
        public List<BE.clsGanancias> Listar()
        {
            List<BE.clsGanancias> ganancias = mapper.Listar();
            return ganancias;
        }
        public bool validate()
        {
            throw new NotImplementedException();
        }
    }
}
