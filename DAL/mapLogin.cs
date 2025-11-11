using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class mapLogin : IDal<BE.clsLogin>
    {
        clsAcceso acceso = new clsAcceso();
        public int Agregar(BE.clsLogin login)
        {
            int fa = 0;
            SqlParameter[] parametro = new SqlParameter[4];
            parametro[0] = new SqlParameter("@IdLogin", login.IdLogin);
            parametro[1] = new SqlParameter("@Usuario", login.Usuario);
            parametro[2] = new SqlParameter("@Contraseña", login.Contraseña);
            parametro[3] = new SqlParameter("@Contraseña", login.Intentos);
            fa = acceso.EscribirConTransacciones("sp_AltaLogin", parametro);
            return fa;
        }
        public int Editar(BE.clsLogin login)
        {
            int fa = 0;
            SqlParameter[] parametro = new SqlParameter[4];
            parametro[0] = new SqlParameter("@IdLogin", login.IdLogin);
            parametro[1] = new SqlParameter("@Usuario", login.Usuario);
            parametro[2] = new SqlParameter("@Contraseña", login.Contraseña);
            parametro[3] = new SqlParameter("@Contraseña", login.Intentos);
            fa = acceso.EscribirConTransacciones("sp_EditarLogin", parametro);
            return fa;
        }
        public int Eliminar(BE.clsLogin login)
        {
            int fa = 0;
            SqlParameter[] parametro = new SqlParameter[1];
            parametro[0] = new SqlParameter("@IdLogin", login.IdLogin);
            fa = acceso.EscribirConTransacciones("sp_BajaLogin", parametro);
            return fa;
        }
        public List<BE.clsLogin> Listar()
        {
            List<BE.clsLogin> ls = new List<BE.clsLogin>();
            DataTable tabla = acceso.Leer("sp_ConsultarLogin", null);
            foreach (DataRow dr in tabla.Rows)
            {
                BE.clsLogin ca = new BE.clsLogin();
                ca.IdLogin = int.Parse(dr["IdLogin"].ToString());
                ca.Usuario = dr["Usuario"].ToString();
                ca.Contraseña = dr["Contraseña"].ToString();
                ca.Intentos
                    = int.Parse(dr["Intentos"].ToString());
                ls.Add(ca);

            }
            return ls;
        }
        public bool CompararUsuario(BE.clsLogin login)
        {
            bool verificacion =false;
            SqlDataReader datareader1;
            datareader1 = acceso.Obtener_DataReader_Solo("Obtener_UsuarioLogin");//,username);
            while (datareader1.Read())
            {
                string usuario_bdd = datareader1.GetString(datareader1.GetOrdinal("Usuario"));
                if (usuario_bdd == login.Usuario)
                {
                    verificacion = true;
                    break;
                }
                else
                {
                    verificacion = false;
                }
            }
            return verificacion;
        }
        public bool CompararContraseña(BE.clsLogin login)
        {
            bool verificacion = false;
            SqlDataReader datareader1;
            datareader1 = acceso.Obtener_DataReader_Solo("Obtener_ContraseñaLogin");
            while (datareader1.Read())
            {
                string Contraseña_bdd = datareader1.GetString(datareader1.GetOrdinal("Contraseña"));
                if (Contraseña_bdd == login.Contraseña)
                {
                    verificacion = true;
                    break;
                }
                else
                {
                    verificacion = false;
                }
            }
            return verificacion;
        }
    }
}
