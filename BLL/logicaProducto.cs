using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class logicaProducto:IBLL<BE.clsProducto>
    {
        IDal<BE.clsProducto> mapper = new mapProducto();
        public int Agregar(BE.clsProducto producto)
        {
            int fa = 0;
            fa=mapper.Agregar(producto);
            return fa;
        }
        public int Editar(BE.clsProducto producto)
        {
            int fa = 0;
            fa=mapper.Editar(producto);
            return fa;
        }
        public int Eliminar(BE.clsProducto producto)
        {
            int fa = 0;
            fa=mapper.Eliminar(producto);
            return fa;
        }
        public List<BE.clsProducto> Listar()
        {
            List<BE.clsProducto> producto= mapper.Listar();
            return producto;
        }
        public bool validate()
        {
            throw new NotImplementedException();
        }
    }
}
