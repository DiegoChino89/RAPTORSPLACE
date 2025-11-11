using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class mapProducto:IDal<BE.clsProducto>
    {
        clsAcceso acceso = new clsAcceso();
        public int Agregar(BE.clsProducto producto)
        {
            int fa = 0;
            SqlParameter[] parametro = new SqlParameter[5];
            parametro[0] = new SqlParameter("@IdProducto",producto.IdProducto);
            parametro[1] = new SqlParameter("@NombreProducto", producto.NombreProducto);
            parametro[2] = new SqlParameter("@Descripcion", producto.Descripcion);
            parametro[3] = new SqlParameter("@Caracteristicas", producto.Caracteristicas);
            parametro[4] = new SqlParameter("@IdCategoria", producto.IdCategoria);
            fa = acceso.EscribirConTransacciones("sp_AltaProducto", parametro);
            return fa;
        }
        public int Editar(BE.clsProducto producto)
        {
            int fa = 0;
            SqlParameter[] parametro = new SqlParameter[5];
            parametro[0] = new SqlParameter("@IdProducto", producto.IdProducto);
            parametro[1] = new SqlParameter("@NombreProducto", producto.NombreProducto);
            parametro[2] = new SqlParameter("@Descripcion", producto.Descripcion);
            parametro[3] = new SqlParameter("@Caracteristicas", producto.Caracteristicas);
            parametro[4] = new SqlParameter("@IdCategoria", producto.IdCategoria);
            fa = acceso.EscribirConTransacciones("sp_ModificarProducto", parametro);
            return fa;
        }
        public int Eliminar(BE.clsProducto producto)
        {
            int fa = 0;
            SqlParameter[] parametro = new SqlParameter[1];
            parametro[0] = new SqlParameter("@IdProducto", producto.IdProducto);
            fa = acceso.EscribirConTransacciones("sp_BajaProducto", parametro);
            return fa;
        }
        public List<BE.clsProducto> Listar()
        {
            List<BE.clsProducto> ls = new List<BE.clsProducto>();
            DataTable tabla = acceso.Leer("sp_ConsultarProducto", null);
            foreach (DataRow dr in tabla.Rows)
            {
                BE.clsProducto nacio = new BE.clsProducto();
                nacio.IdProducto = int.Parse(dr["IdProducto"].ToString());
                nacio.NombreProducto = dr["NombreProducto"].ToString();
                nacio.Descripcion = (dr["Descripcion"].ToString());
                nacio.Caracteristicas = dr["Caracteristicas"].ToString();
                nacio.IdCategoria = int.Parse(dr["IdCategoria"].ToString());
                ls.Add(nacio);

            }
            return ls;
        }
    }
}
