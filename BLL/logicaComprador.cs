using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class logicaComprador:IBLL<BE.clsComprador>
    {
        IDal<BE.clsComprador> mapper = new mapComprador();
        public int Agregar(BE.clsComprador comprador)
        {
            int fa = 0;
            fa=mapper.Agregar(comprador);
            return fa;
        }
        public int Editar(BE.clsComprador comprador)
        {
            int fa = 0;
            fa=mapper.Editar(comprador);
            return fa;
        }
        public int Eliminar(BE.clsComprador comprador)
        {
            int fa = 0;
            fa=mapper.Eliminar(comprador);
            return fa;
        }
        public List<BE.clsComprador> Listar()
        {
            List<BE.clsComprador> comprador = mapper.Listar();
            return comprador;
        }
        public bool validate()
        {
            throw new NotImplementedException();
        }
    }
}
