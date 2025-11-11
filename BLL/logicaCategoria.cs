using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class logicaCategoria : IBLL<BE.clsCategoria>
    {
        IDal<BE.clsCategoria> mapper = new mapCategoria();
        public int Agregar(BE.clsCategoria categoria)
        {
            int fa = 0;
            fa = mapper.Agregar(categoria);

            return fa;
        }

        public int Editar(BE.clsCategoria categoria)
        {
            int fa = 0;
            fa = mapper.Editar(categoria);

            return fa;
        }

        public int Eliminar(BE.clsCategoria categoria)
        {
            int fa = 0;
            fa = mapper.Eliminar(categoria);

            return fa;
        }

        public List<BE.clsCategoria> Listar()
        {
            List<BE.clsCategoria> categoria = mapper.Listar();
            return categoria;
        }

        public bool validate()
        {
            throw new NotImplementedException();
        }
    }
}
