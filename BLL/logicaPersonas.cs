using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class logicaPersonas:IBLL<BE.clsPersonas>
    {
        IDal<BE.clsPersonas> mapper = new mapPersonas();
        public int Agregar(BE.clsPersonas personas)
        {
            int fa = 0;
            fa= mapper.Agregar(personas);
            return fa;
        }
        public int Editar(BE.clsPersonas personas)
        {
            int fa = 0;
            fa= mapper.Editar(personas);
            return fa;
        }
        public int Eliminar(BE.clsPersonas personas)
        {
            int fa = 0;
            fa= mapper.Eliminar(personas);
            return fa;
        }
        public List<BE.clsPersonas> Listar()
        {
            List<BE.clsPersonas> personas = mapper.Listar();
            return personas;
        }
        public bool validate()
        {
            throw new NotImplementedException();
        }
    }
}
