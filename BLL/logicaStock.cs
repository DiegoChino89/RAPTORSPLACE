using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class logicaStock:IDal<BE.clsStock>
    {
        IDal<BE.clsStock> mapper = new mapStock();
        public int Agregar(BE.clsStock stock)
        {
            int fa = 0;
            fa=mapper.Agregar(stock);
            return fa;
        }
        public int Editar(BE.clsStock stock)
        {
            int fa = 0;
            fa=mapper.Editar(stock);
            return fa; 
        }
        public int Eliminar(BE.clsStock stock)
        {
            int fa = 0;
            fa =mapper.Eliminar(stock);
            return fa;
        }
        public List<BE.clsStock> Listar()
        {
            List<BE.clsStock> stock = mapper.Listar();
            return stock;
        }
        public bool validated()
        {
            throw new NotImplementedException();
        }
    }
}
