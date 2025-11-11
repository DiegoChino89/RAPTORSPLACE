using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class mapPrecios:IDal<BE.clsPrecios>
    {
        clsAcceso acceso = new clsAcceso();
        public int Agregar(BE.clsPrecios precios)
        {
            int fa = 0;
            SqlParameter[] parametro = new SqlParameter[5];
            parametro[0] = new SqlParameter("@IdPrecio", precios.IdPrecio);
            parametro[1] = new SqlParameter("@FechaPrecio", precios.FechaPrecio);
            parametro[2] = new SqlParameter("@IdProducto", precios.IdProducto);
            parametro[3] = new SqlParameter("@IdMoneda", precios.IdMoneda);
            parametro[4] = new SqlParameter("@Precio", precios.Precio );
            fa = acceso.EscribirConTransacciones("sp_AltaPrecio",parametro);
            return fa;
        }
        public int Editar(BE.clsPrecios precios)
        {
            int fa = 0;
            SqlParameter[] parametro = new SqlParameter[5];
            parametro[0] = new SqlParameter("@IdPrecio", precios.IdPrecio);
            parametro[1] = new SqlParameter("@FechaPrecio", precios.FechaPrecio);
            parametro[2] = new SqlParameter("@IdProducto", precios.IdProducto);
            parametro[3] = new SqlParameter("@IdMoneda", precios.IdMoneda);
            parametro[4] = new SqlParameter("@Precio", precios.Precio);
            fa = acceso.EscribirConTransacciones("sp_EditarPrecio", parametro);
            return fa;
        }
        public int Eliminar(BE.clsPrecios precios)
        {
            int fa = 0;
            SqlParameter[] parametro = new SqlParameter[1];
            parametro[0] = new SqlParameter("@IdPrecio", precios.IdPrecio);

            fa = acceso.EscribirConTransacciones("sp_BajaPrecio", parametro);
            return fa;
        }
        public List<BE.clsPrecios> Listar()
        {
            List<BE.clsPrecios> listaPrecios = new List<BE.clsPrecios> ();
            DataTable tabla = acceso.Leer("spConsultarPrecios",null);
            foreach(DataRow dr in tabla.Rows)
            {
                BE.clsPrecios precio = new BE.clsPrecios();
                precio.IdPrecio = int.Parse(dr["IdPrecio"].ToString());
                precio.FechaPrecio = DateTime.Parse(dr["FechaPrecio"].ToString());
                precio.IdProducto = int.Parse(dr["IdProducto"].ToString());
                precio.IdMoneda = int.Parse(dr["IdMoneda"].ToString());
                precio.Precio = int.Parse(dr["Precio"].ToString());
            }
            return listaPrecios;
        }
    }
}
