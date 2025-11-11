using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class mapGanancias : IDal<BE.clsGanancias>
    {
        clsAcceso acceso = new clsAcceso();
        public int Agregar(BE.clsGanancias ganancias)
        {
            int fa = 0;
            SqlParameter[] parametro = new SqlParameter[2];
            parametro[0] = new SqlParameter("@IdDia", ganancias.IdDia);
            parametro[1] = new SqlParameter("@Ganancias", ganancias.Ganancias);
            fa = acceso.EscribirConTransacciones("sp_AltaGanancias", parametro);
            return fa;
        }
        public int Editar(BE.clsGanancias ganancias)
        {
            int fa = 0;
            SqlParameter[] parametro = new SqlParameter[2];
            parametro[0] = new SqlParameter("@IdDia", ganancias.IdDia);
            parametro[1] = new SqlParameter("@Ganancias", ganancias.Ganancias);
            fa = acceso.EscribirConTransacciones("sp_EditarGanancias", parametro);
            return fa;
        }
        public int Eliminar(BE.clsGanancias ganancias)
        {
            int fa = 0;
            SqlParameter[] parametro = new SqlParameter[1];
            parametro[0] = new SqlParameter("@IdDia", ganancias.IdDia);
            fa = acceso.EscribirConTransacciones("sp_EditarGanancias", parametro);
            return fa;
        }
        public List<BE.clsGanancias> Listar()
        {
            List<BE.clsGanancias> lista = new List<BE.clsGanancias>();
            DataTable tabla = acceso.Leer("sp_ConsultarGanancias", null);
            foreach (DataRow dr in tabla.Rows)
            {
                BE.clsGanancias ganancias = new BE.clsGanancias();
                ganancias.IdDia = int.Parse(dr["IdDia"].ToString());
                ganancias.Ganancias = int.Parse(dr["Ganancias"].ToString());
                lista.Add(ganancias);
            }
            return lista;
        }
    }
}
