using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class logicaDueño:IBLL<BE.clsDueño>
    {
        IDal<BE.clsDueño> mapper = new mapDueño();
        public int Agregar(BE.clsDueño dueño)
        {
            int fa = 0;
            fa = mapper.Agregar(dueño);
            return fa;
        }
        public int Editar(BE.clsDueño dueño)
        {
            int fa = 0;
            fa = mapper.Editar(dueño);
            return fa;
        }
        public int Eliminar(BE.clsDueño dueño)
        {
            int fa = 0;
            fa = mapper.Eliminar(dueño);
            return fa;
        }
        public List<BE.clsDueño> Listar()
        {
            List<BE.clsDueño> dueño = mapper.Listar();
            return dueño;
        }
        public bool validate()
        {
            throw new NotImplementedException();
        }
    }
}
