using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public interface IBLL<T>
    {
        int Agregar(T valor);
        int Editar(T valor);
        int Eliminar(T valor);
        List<T> Listar();
        Boolean validate();

    }
}
