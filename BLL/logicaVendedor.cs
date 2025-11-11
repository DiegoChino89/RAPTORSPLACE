using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class logicaVendedor:IBLL<BE.clsVendedor>
    {
        IDal<BE.clsVendedor> mapper = new mapVendedor();
        public int Agregar(BE.clsVendedor vendedor)
        {
            int fa = 0;
            fa = mapper.Agregar(vendedor);
            return fa;
        }
        public int Editar(BE.clsVendedor vendedor)
        {
            int fa = 0;
            fa=mapper.Editar(vendedor);
            return fa;
        }
        public int Eliminar(BE.clsVendedor vendedor)
        {
            int fa = 0;
            fa=mapper.Eliminar(vendedor);
            return fa;
        }
        public List<BE.clsVendedor> Listar()
        {
            List<BE.clsVendedor> vendedor = mapper.Listar();
            return vendedor;
        }
        public bool validate()
        {
            throw new NotImplementedException();
        }
    }
}
