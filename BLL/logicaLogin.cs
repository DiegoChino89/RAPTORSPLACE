using DAL;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public   class logicaLogin :IBLL<BE.clsLogin>
    {
        IDal<BE.clsLogin> Imapper = new mapLogin();
        DAL.mapLogin mapper = new DAL.mapLogin();
        public int Agregar(BE.clsLogin login)
        {
            int fa = 0;
            fa = Imapper.Agregar(login);

            return fa;
        }
        public int Editar(BE.clsLogin login)
        {
            int fa = 0;
            fa = Imapper.Editar(login);

            return fa;
        }
        public int Eliminar(BE.clsLogin login)
        {
            int fa = 0;
            fa = Imapper.Eliminar(login);           
            return fa;
        }
        public List<BE.clsLogin> Listar()
        {
            List<BE.clsLogin> login = Imapper.Listar();
            return login;
        }
        public bool validate()
        {
            throw new NotImplementedException();
        }
       public bool CompararUsuario(BE.clsLogin login)
        {
            bool verificacion = false;
            verificacion = mapper.CompararUsuario(login);
            return verificacion;
        }
        public bool CompararContraseña(BE.clsLogin login)
        {
            bool verificacion = false;
            verificacion = mapper.CompararContraseña(login);
            return verificacion;
        }
    }
}
