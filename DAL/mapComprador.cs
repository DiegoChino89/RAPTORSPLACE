using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class mapComprador :IDal<BE.clsComprador>
    {
        clsAcceso acceso = new clsAcceso();
        public int Agregar(BE.clsComprador comprador)
        {
            int fa = 0;
            SqlParameter[] parametro = new SqlParameter[4];
            parametro[0] = new SqlParameter("@IdComprador", comprador.IdComprador);
            parametro[1] = new SqlParameter("@Dni", comprador.Dni);
            parametro[2] = new SqlParameter("@FechaAlta", comprador.FechaAlta);
            parametro[3] = new SqlParameter("@CantidadCompras", comprador.CantidadCompras);
            fa = acceso.EscribirConTransacciones("sp_AltaComprador",parametro);
            return fa;
        }
        public int Editar(BE.clsComprador comprador)
        {
            int fa = 0;
            SqlParameter[] parametro = new SqlParameter[4];
            parametro[0] = new SqlParameter("@IdComprador", comprador.IdComprador);
            parametro[1] = new SqlParameter("@Dni", comprador.Dni);
            parametro[2] = new SqlParameter("@FechaAlta", comprador.FechaAlta);
            parametro[3] = new SqlParameter("@CantidadCompras", comprador.CantidadCompras);
            fa = acceso.EscribirConTransacciones("sp_EditarComprador",parametro);
            return fa;
        }
        public int Eliminar(BE.clsComprador comprador)
        {
            int fa = 0;
            SqlParameter[] parametro = new SqlParameter[1];
            parametro[0] = new SqlParameter("@IdComprador", comprador.IdComprador);
            fa = acceso.EscribirConTransacciones("sp_BajaComprador",parametro);
            return fa;
        }
        public List<BE.clsComprador> Listar()
        {
            List<BE.clsComprador> ls = new List<BE.clsComprador>();
            DataTable table = acceso.Leer("sp_ConsultarComprador",null);
            return ls;
        }
    }
}
