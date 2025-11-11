using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class mapMoneda:IDal<BE.clsMoneda>
    {
        clsAcceso acceso = new clsAcceso();
        public int Agregar(BE.clsMoneda moneda)
        {
            int fa = 0;
            SqlParameter[] parametro = new SqlParameter[4];
            parametro[0] = new SqlParameter("@IdMoneda", moneda.IdMoneda);
            parametro[1] = new SqlParameter("@Nombre", moneda.Nombre);
            parametro[2] = new SqlParameter("@ValorEnDolares", moneda.ValorEnDolares);
            parametro[3] = new SqlParameter("@Valor", moneda.Valor);
            fa = acceso.EscribirConTransacciones("sp_AltaMoneda", parametro);
            return fa;
        }
        public int Editar(BE.clsMoneda moneda)
        {
            int fa = 0;
            SqlParameter[] parametro = new SqlParameter[4];
            parametro[0] = new SqlParameter("@IdMoneda", moneda.IdMoneda);
            parametro[1] = new SqlParameter("@Nombre", moneda.Nombre);
            parametro[2] = new SqlParameter("@ValorEnDolares", moneda.ValorEnDolares);
            parametro[3] = new SqlParameter("@Valor", moneda.Valor);
            fa = acceso.EscribirConTransacciones("sp_EditarMoneda", parametro);
            return fa;
        }
        public int Eliminar(BE.clsMoneda moneda)
        {
            int fa = 0;
            SqlParameter[] parametro = new SqlParameter[1];
            parametro[0] = new SqlParameter("@IdMoneda", moneda.IdMoneda);
            fa = acceso.EscribirConTransacciones("sp_BajaMoneda", parametro);
            return fa;
        }
        public List<BE.clsMoneda> Listar()
        {
            List<BE.clsMoneda> ls = new List<BE.clsMoneda>();
            DataTable tabla = acceso.Leer("sp_ConsultarNacionalidad", null);
            foreach (DataRow dr in tabla.Rows)
            {
                BE.clsMoneda nacio = new BE.clsMoneda();
                nacio.IdMoneda = int.Parse(dr["IdMoneda"].ToString());
                nacio.Nombre = dr["Nombre"].ToString();
                nacio.ValorEnDolares = int.Parse(dr["ValorEnDolares"].ToString());
                nacio.Valor = int.Parse(dr["Valor"].ToString());
                ls.Add(nacio);
            }
            return ls;
        }
    }
}
