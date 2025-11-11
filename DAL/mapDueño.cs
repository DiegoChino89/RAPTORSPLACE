using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class mapDueño:IDal<BE.clsDueño>
    {
        clsAcceso acceso = new clsAcceso();
        public int Agregar(BE.clsDueño dueño)
        {
            int fa = 0;
            SqlParameter[] parametro = new SqlParameter[4];
            parametro[0] = new SqlParameter("@IdDueno", dueño.IdDueno);
            parametro[1] = new SqlParameter("@Dni", dueño.Dni);
            parametro[2] = new SqlParameter("@Ganancias", dueño.Ganancias);
            parametro[3] = new SqlParameter("@PorcentajeVentas", dueño.PorcentajeVentas);
            fa = acceso.EscribirConTransacciones("sp_AltaDueño",parametro);
            return fa;
        }
        public int Editar(BE.clsDueño dueño)
        {
            int fa = 0;
            SqlParameter[] parametro = new SqlParameter[4];
            parametro[0] = new SqlParameter("@IdDueno", dueño.IdDueno);
            parametro[1] = new SqlParameter("@Dni", dueño.Dni);
            parametro[2] = new SqlParameter("@Ganancias", dueño.Ganancias);
            parametro[3] = new SqlParameter("@PorcentajeVentas", dueño.PorcentajeVentas);
            fa = acceso.EscribirConTransacciones("sp_EditarDueño", parametro);
            return fa;
        }

        public int Eliminar(BE.clsDueño dueño)
        {
            int fa = 0;
            SqlParameter[] parametro = new SqlParameter[1];
            parametro[0] = new SqlParameter("@IdDueno", dueño.IdDueno);
            fa = acceso.EscribirConTransacciones("sp_BajaDueño", parametro);
            return fa;
        }

        public List<BE.clsDueño> Listar()
        {
            List<BE.clsDueño> lista = new List<BE.clsDueño>();
            DataTable tabla = acceso.Leer("sp_ConsultarDueño", null);
            foreach (DataRow dr in tabla.Rows)
            {
                BE.clsDueño dueño = new BE.clsDueño();
                dueño.IdDueno = int.Parse(dr["IdDueno"].ToString());
                dueño.Dni = int.Parse(dr["Dni"].ToString());
                dueño.Ganancias = int.Parse(dr["Ganancias"].ToString());
                dueño.PorcentajeVentas = int.Parse(dr["PorcentajeVentas"].ToString());
                lista.Add(dueño);
            }
            return lista;
        }

        public bool validate()
        {
            throw new NotImplementedException();
        }
    }
}
