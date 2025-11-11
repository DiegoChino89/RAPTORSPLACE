using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public interface IDal<T>
    {
        int Agregar(T valor);
        int Editar(T valor);
        int Eliminar(T valor);
        List<T> Listar();
    }
}
