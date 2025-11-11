using BE;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class mapStock:IDal<BE.clsStock>
    {
        clsAcceso acceso = new clsAcceso();
        public int Agregar(BE.clsStock stock)
        {
            int fa = 0;
            SqlParameter[] parametro = new SqlParameter[7];
            parametro[0] = new SqlParameter("@IdStock", stock.IdStock);
            parametro[1] = new SqlParameter("@IdProducto", stock.IdProducto);
            parametro[2] = new SqlParameter("@CantidadIngreso", stock.CantidadIngreso);
            parametro[3] = new SqlParameter("@CantidadSalida", stock.CantidadSalida);
            parametro[4] = new SqlParameter("@Ingreso", stock.Ingreso);
            parametro[5] = new SqlParameter("@Salida", stock.Salida);
            parametro[6] = new SqlParameter("@IdPrecio", stock.IdPrecio);
            fa = acceso.EscribirConTransacciones("sp_AltaStock", parametro);

            return fa;
        }

        public int Editar(BE.clsStock stock)
        {
            int fa = 0;
            SqlParameter[] parametro = new SqlParameter[3];
            parametro[0] = new SqlParameter("@IdStock", stock.IdStock);
            parametro[1] = new SqlParameter("@IdProducto", stock.IdProducto);
            parametro[2] = new SqlParameter("@CantidadIngreso", stock.CantidadIngreso);
            parametro[3] = new SqlParameter("@CantidadSalida", stock.CantidadSalida);
            parametro[4] = new SqlParameter("@Ingreso", stock.Ingreso);
            parametro[5] = new SqlParameter("@Salida", stock.Salida);
            parametro[6] = new SqlParameter("@IdPrecio", stock.IdPrecio);
            fa = acceso.EscribirConTransacciones("sp_ModificarStock", parametro);

            return fa;
        }

        public int Eliminar(BE.clsStock stock)
        {
            int fa = 0;
            SqlParameter[] parametro = new SqlParameter[1];
            parametro[0] = new SqlParameter("@IdStock", stock.IdStock);
            fa = acceso.EscribirConTransacciones("sp_BajaStock", parametro);

            return fa;
        }

        public List<BE.clsStock> Listar()
        {
            List<BE.clsStock> ls = new List<BE.clsStock>();
            DataTable tabla = acceso.Leer("sp_ConsultarNacionalidad", null);
            foreach (DataRow dr in tabla.Rows)
            {
                BE.clsStock stock = new BE.clsStock();
                stock.IdStock = int.Parse(dr["IdStock"].ToString());
                stock.IdProducto = int.Parse(dr["IdProducto"].ToString());
                stock.CantidadIngreso = int.Parse(dr["IdNacionalidad"].ToString());
                stock.CantidadSalida = int.Parse(dr["Nacionalidades"].ToString());
                stock.Ingreso = DateTime.Parse(dr["Ingreso"].ToString());
                stock.Salida = DateTime.Parse(dr["Salida"].ToString());
                stock.IdPrecio = int.Parse(dr["IdPrecio"].ToString());
                ls.Add(stock);
            }
            return ls;
        }
    }
}
