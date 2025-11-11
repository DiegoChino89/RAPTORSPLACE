using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class mapVendedor:IDal<BE.clsVendedor>
    {
        clsAcceso acceso = new clsAcceso();
        public int Agregar(BE.clsVendedor vendedor)
        {
            int fa = 0;
            SqlParameter[] parametro = new SqlParameter[4];
            parametro[0] = new SqlParameter("@IdVendedor", vendedor.IdVendedor);
            parametro[1] = new SqlParameter("@Dni", vendedor.Dni);
            parametro[2] = new SqlParameter("@Ganancias", vendedor.Ganancias);
            parametro[3] = new SqlParameter("@PorcentajeVentas", vendedor.PorcentajeVentas);
            fa = acceso.EscribirConTransacciones("sp_AltaVendedor", parametro);
            return fa;
        }
        public int Editar(BE.clsVendedor vendedor)
        {
            int fa = 0;
            SqlParameter[] parametro = new SqlParameter[4];
            parametro[0] = new SqlParameter("@IdVendedor", vendedor.IdVendedor);
            parametro[1] = new SqlParameter("@Dni", vendedor.Dni);
            parametro[2] = new SqlParameter("@Ganancias", vendedor.Ganancias);
            parametro[3] = new SqlParameter("@PorcentajeVentas", vendedor.PorcentajeVentas);
            fa = acceso.EscribirConTransacciones("sp_EditarVendedor", parametro);
            return fa;
        }
        public int Eliminar(BE.clsVendedor vendedor)
        {
            int fa = 0;
            SqlParameter[] parametro = new SqlParameter[4];
            parametro[0] = new SqlParameter("@IdVendedor", vendedor.IdVendedor);
            parametro[1] = new SqlParameter("@Dni", vendedor.Dni);
            parametro[2] = new SqlParameter("@Ganancias", vendedor.Ganancias);
            parametro[3] = new SqlParameter("@PorcentajeVentas", vendedor.PorcentajeVentas);
            fa = acceso.EscribirConTransacciones("sp_BajaVendedor", parametro);
            return fa;
        }
        public List<BE.clsVendedor> Listar()
        {
            List<BE.clsVendedor> lista = new List<BE.clsVendedor>();
            DataTable tabla = acceso.Leer("sp_ConsultarVendedor", null);
            foreach (DataRow dr in tabla.Rows)
            {
                BE.clsVendedor vendedor = new BE.clsVendedor();
                vendedor.IdVendedor = int.Parse(dr["IdVendedor"].ToString());
                vendedor.Dni = int.Parse(dr["Dni"].ToString());
                vendedor.Ganancias = int.Parse(dr["Ganancias"].ToString());
                vendedor.PorcentajeVentas = int.Parse(dr["PorcentajeVentas"].ToString());
                lista.Add(vendedor);
            }
            return lista;
        }
    }
}
