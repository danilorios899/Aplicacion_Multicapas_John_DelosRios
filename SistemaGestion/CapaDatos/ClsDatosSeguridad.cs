using System.Data;
using System.Data.SqlClient;
using CapaEntidades;

namespace CapaDatos
{
    public class ClsDatosSeguridad
    {
        private ClsConexion conexion = new ClsConexion();

        public ClsSeguridad Login(string usuario, string password)
        {
            ClsSeguridad objSeguridad = null;
            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("SP_LOGIN", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Usuario", usuario);
                cmd.Parameters.AddWithValue("@Password", password);
                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    objSeguridad = new ClsSeguridad
                    {
                        IdUsuario = (int)dr["IdUsuario"],
                        Usuario = dr["Usuario"].ToString(),
                        Nombre = dr["Nombre"].ToString(),
                        Perfil = dr["Perfil"].ToString()
                    };
                }
            }
            return objSeguridad;
        }

        public DataTable Listar()
        {
            DataTable dt = new DataTable();
            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("SP_LISTAR_SEGURIDAD", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        public void Actualizar(ClsSeguridad obj)
        {
            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("SP_ACTUALIZAR_SEGURIDAD", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdUsuario", obj.IdUsuario);
                cmd.Parameters.AddWithValue("@Usuario", obj.Usuario);
                cmd.Parameters.AddWithValue("@Password", obj.Password);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
