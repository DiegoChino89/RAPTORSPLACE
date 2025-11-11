using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class mapPersonas:IDal<BE.clsPersonas>
    {
        clsAcceso acceso = new clsAcceso();
        public int Agregar(BE.clsPersonas personas)
        {
            int fa = 0;
            SqlParameter[] parametro = new SqlParameter[3];
            parametro[0] = new SqlParameter("@Dni",personas.Dni);
            parametro[1] = new SqlParameter("@Nombre", personas.Nombre);
            parametro[2] = new SqlParameter("@Apellido",personas.Apellido);
            fa = acceso.EscribirConTransacciones("sp_AltaPersonas",parametro);
            return fa;
        }
        public int Editar(BE.clsPersonas personas)
        {
            int fa = 0;
            SqlParameter[] parametro = new SqlParameter[3];
            parametro[0] = new SqlParameter("@Dni",personas.Dni);
            parametro[1] = new SqlParameter("@Nombre",personas.Nombre);
            parametro[2] = new SqlParameter("@Apellido",personas.Apellido);
            fa = acceso.EscribirConTransacciones("sp_EditarPersonas",parametro);
            return fa;
        }
        public int Eliminar(BE.clsPersonas personas)
        {
            int fa = 0;
            SqlParameter[] parametro = new SqlParameter[3];
            parametro[0] = new SqlParameter();
            parametro[1] = new SqlParameter();
            parametro[2]=new SqlParameter();
            fa = acceso.EscribirConTransacciones("sp_BajaPersonas",parametro);
            return fa;
        }
        public List<BE.clsPersonas> Listar()
        {
            List<BE.clsPersonas> listaPersonas = new List<BE.clsPersonas>();
            DataTable tabla = acceso.Leer("sp_ConsultarPersonas",null);
            foreach(DataRow dr in tabla.Rows)
            {
                BE.clsPersonas personas = new BE.clsPersonas();
                personas.Dni = int.Parse(dr["Dni"].ToString());
                personas.Nombre = dr["Nombre"].ToString();
                personas.Apellido = dr["Apellido"].ToString();
                listaPersonas.Add(personas);
            }
            return listaPersonas;
        }
    }
}
