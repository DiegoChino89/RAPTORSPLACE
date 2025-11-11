using BE;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class mapVentas:IDal<BE.clsVentas>   
    {
        clsAcceso acceso = new clsAcceso();
        public int Agregar(BE.clsVentas ventas)
        {
            int fa = 0;
            SqlParameter[] parametro = new SqlParameter[6];
            parametro[0] = new SqlParameter("@IdVenta", ventas.IdVenta);
            parametro[1] = new SqlParameter("@DniComprador", ventas.DniComprador);
            parametro[2] = new SqlParameter("@DniVendedor", ventas.DniVendedor);
            parametro[3] = new SqlParameter("@IdStock", ventas.IdStock);
            parametro[4] = new SqlParameter("@Cantidad", ventas.Cantidad);
            parametro[5] = new SqlParameter("@IdMoneda", ventas.IdMoneda);
            fa = acceso.EscribirConTransacciones("sp_AltaVentas", parametro);
            return 0;
        }
        public int Editar(BE.clsVentas ventas)
        {
            int fa = 0;
            SqlParameter[] parametro = new SqlParameter[6];
            parametro[0] = new SqlParameter("@IdVenta", ventas.IdVenta);
            parametro[1] = new SqlParameter("@DniComprador", ventas.DniComprador);
            parametro[2] = new SqlParameter("@DniVendedor", ventas.DniVendedor);
            parametro[3] = new SqlParameter("@IdStock", ventas.IdStock);
            parametro[4] = new SqlParameter("@Cantidad", ventas.Cantidad);
            parametro[5] = new SqlParameter("@IdMoneda", ventas.IdMoneda);
            fa = acceso.EscribirConTransacciones("sp_EditarVentas", parametro);
            return 0;
        }
        public int Eliminar(BE.clsVentas ventas)
        {
            int fa = 0;
            SqlParameter[] parametro = new SqlParameter[1];
            parametro[0] = new SqlParameter("@IdVenta", ventas.IdVenta);
            fa = acceso.EscribirConTransacciones("sp_BajaVentas", parametro);
            return 0;
        }
        public List<BE.clsVentas> Listar()
        {
            List<BE.clsVentas> lista = new List<clsVentas> ();
            DataTable tabla = acceso.Leer("sp_ConsultarVentas",null);
            foreach(DataRow dr in tabla.Rows)
            {
                BE.clsVentas ventas = new BE.clsVentas();
                ventas.IdVenta = int.Parse(dr["IdVenta"].ToString());
                ventas.DniComprador = int.Parse(dr["DniComprador"].ToString());
                ventas.DniVendedor = int.Parse(dr["DniVendedor"].ToString());
                ventas.IdStock = int.Parse(dr["IdStock"].ToString());
                ventas.Cantidad = int.Parse(dr["Cantidad"].ToString());
                ventas.IdMoneda = int.Parse(dr["IdMoneda"].ToString());
            }
            return lista;
        }
    }
}
