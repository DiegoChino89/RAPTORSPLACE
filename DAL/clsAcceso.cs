using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class clsAcceso
    {
        SqlConnection conexion_sql = new SqlConnection();
        SqlCommand comando_csharp_sql = new SqlCommand();
        SqlTransaction transacciones;
        SqlDataReader sololectura;
        public void Conectar()
        {
            conexion_sql.ConnectionString = @"Data Source =.; Initial Catalog = RaptorsPlace; Integrated Security = True";
            conexion_sql.Open();
        }
        public void Desconectar()
        {
            conexion_sql.Close(); 
        }
        public int EscribirConTransacciones(string StoredProcedure, SqlParameter[] parametro)
        {
            int contadorDeFilas = 0;
            Conectar();
            comando_csharp_sql.Connection = conexion_sql;
            comando_csharp_sql.CommandType = CommandType.StoredProcedure;
            comando_csharp_sql.CommandText = StoredProcedure;
            transacciones= conexion_sql.BeginTransaction();
                //conexion_sql.BeginTransaction();
            try
            {
                if(parametro!=null)
                {
                    comando_csharp_sql.Parameters.AddRange(parametro);
                    comando_csharp_sql.Transaction = transacciones;
                    contadorDeFilas=comando_csharp_sql.ExecuteNonQuery();
                    transacciones.Commit();
                }
                else
                {
                    transacciones.Commit ();
                }
            }
            catch 
            {
                transacciones.Rollback ();
            }
            return contadorDeFilas;
        }
        public DataTable Leer(string StoredProcedure, SqlParameter[]parametro)
        {
            DataTable TablaDeDatos = new DataTable();
            SqlDataAdapter AdaptadorSql = new SqlDataAdapter();
            Conectar();
            comando_csharp_sql.Connection= conexion_sql;
            comando_csharp_sql.CommandType=CommandType.StoredProcedure;
            comando_csharp_sql.CommandText= StoredProcedure;
            if(parametro!=null)
            {
                comando_csharp_sql.ExecuteReader();
            }
            AdaptadorSql.SelectCommand=comando_csharp_sql;
            AdaptadorSql.Fill(TablaDeDatos);
            Desconectar();
            return TablaDeDatos;
        }
        public SqlDataReader Obtener_DataReader_Solo(string sqlStoredProcedure)
        {
            comando_csharp_sql.Parameters.Clear();
            if (sololectura != null)
            {
                sololectura.Close();
            }
            Desconectar();
            try
            {
                Conectar(); // Abre la conexión antes de utilizarla
                comando_csharp_sql.Connection = conexion_sql; // Usa la conexión actual
                comando_csharp_sql.CommandText = sqlStoredProcedure;
                comando_csharp_sql.CommandType = CommandType.StoredProcedure;
                //comando.Parameters.AddWithValue("@" + sqlStoredProcedure, id);
                sololectura = comando_csharp_sql.ExecuteReader();
                comando_csharp_sql.Parameters.Clear();
            }
            catch (Exception ex)
            {
                // Maneja la excepción adecuadamente
                throw ex;
            }
            return sololectura;
        }
        public SqlDataReader Obtener_DataReader(string nombreStoredProcedure, SqlParameter[] parametros)
        {
            // Limpia cualquier configuración previa
            comando_csharp_sql.Parameters.Clear();
            // Cierra el lector anterior si sigue abierto
            if (sololectura != null && !sololectura.IsClosed)
            {
                sololectura.Close();
            }
            // Cierra conexión anterior si está abierta
            Desconectar();
            try
            {
                // Abre la conexión actual
                Conectar();
                comando_csharp_sql.Connection = conexion_sql;
                // Configura el comando
                comando_csharp_sql.CommandText = nombreStoredProcedure;
                comando_csharp_sql.CommandType = CommandType.StoredProcedure;
                // Agrega los parámetros recibidos, si los hay
                if (parametros != null)
                {
                    comando_csharp_sql.Parameters.AddRange(parametros);
                }
                // Ejecuta el lector
                sololectura = comando_csharp_sql.ExecuteReader();
                // Limpia los parámetros (buena práctica)
                comando_csharp_sql.Parameters.Clear();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener el DataReader: " + ex.Message, ex);
            }

            return sololectura;
        }

        
    }
}
