using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class mapCategoria : IDal<BE.clsCategoria>
    {
        clsAcceso acceso = new clsAcceso();
        public int Agregar(BE.clsCategoria categoria)
        {
            int fa = 0;
            SqlParameter[] parametro = new SqlParameter[2];
            parametro[0] = new SqlParameter("@IdCategoria", categoria.IdCategoria);
            parametro[1] = new SqlParameter("@NombreCategoria", categoria.NombreCategoria);
            fa = acceso.EscribirConTransacciones("sp_AltaCategoria", parametro);
            return fa;
        }
        public int Editar(BE.clsCategoria categoria)
        {
            int fa = 0;
            SqlParameter[] parametro = new SqlParameter[2];
            parametro[0] = new SqlParameter("@IdCategoria", categoria.IdCategoria);
            parametro[1] = new SqlParameter("@NombreCategoria", categoria.NombreCategoria);
            fa = acceso.EscribirConTransacciones("sp_EditarCategoria", parametro);
            return fa;
        }
        public int Eliminar(BE.clsCategoria categoria)
        {
            int fa = 0;
            SqlParameter[] parametro = new SqlParameter[2];
            parametro[0] = new SqlParameter("@IdCategoria", categoria.IdCategoria);
            parametro[1] = new SqlParameter("@NombreCategoria", categoria.NombreCategoria);
            fa = acceso.EscribirConTransacciones("sp_BajaCategoria", parametro);
            return fa;
        }
        public List<BE.clsCategoria > Listar()
        {
            List<BE.clsCategoria> ls = new List<BE.clsCategoria>();
            DataTable tabla = acceso.Leer("sp_ConsultarCategoria", null);
            foreach (DataRow dr in tabla.Rows)
            {
                BE.clsCategoria ca = new BE.clsCategoria();
                ca.IdCategoria = int.Parse(dr["IdCategoria"].ToString());
                ca.NombreCategoria = dr["NombreCategoria"].ToString();
                ls.Add(ca);

            }
            return ls;
        }
        public List<BE.clsCategoria> CargarCombo()
        {
            List<BE.clsCategoria> lista_categoria = new List<BE.clsCategoria> ();

            return lista_categoria;
        }
    }
}
