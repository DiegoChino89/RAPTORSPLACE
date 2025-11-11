using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class logicaMoneda:IBLL<BE.clsMoneda>
    {
        IDal<BE.clsMoneda> mapper = new mapMoneda();
        public int Agregar(BE.clsMoneda moneda)
        {
            int fa = 0;
            fa = mapper.Agregar(moneda);
            return fa;
        }
        public int Editar(BE.clsMoneda moneda)
        {
            int fa = 0;
            fa=mapper.Editar(moneda);
            return fa;
        }
        public int Eliminar(BE.clsMoneda moneda)
        {
            int fa = 0;
            fa = mapper.Eliminar(moneda);
            return fa;
        }
        public List<BE.clsMoneda> Listar()
        {
            List<BE.clsMoneda> moneda =mapper.Listar();
            return moneda;
        }
        public bool validate()
        {
            throw new NotImplementedException();
        }
    }
}
