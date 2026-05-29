using System.Data;
using System.Data.SqlClient;
using CapaEntidades;

namespace CapaDatos
{
    public class ClsDatosCliente
    {
        private ClsConexion conexion = new ClsConexion();

        public DataTable Listar()
        {
            DataTable dt = new DataTable();
            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("SP_LISTAR_CLIENTES", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                new SqlDataAdapter(cmd).Fill(dt);
            }
            return dt;
        }

        public ClsCliente Buscar(int idCliente)
        {
            ClsCliente obj = null;
            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("SP_BUSCAR_CLIENTE", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdCliente", idCliente);
                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    obj = new ClsCliente
                    {
                        IdCliente  = (int)dr["IdCliente"],
                        Nombres    = dr["Nombres"].ToString(),
                        Apellidos  = dr["Apellidos"].ToString(),
                        Documento  = dr["Documento"].ToString(),
                        Telefono   = dr["Telefono"].ToString(),
                        Email      = dr["Email"].ToString(),
                        Direccion  = dr["Direccion"].ToString(),
                        Estado     = (bool)dr["Estado"]
                    };
                }
            }
            return obj;
        }

        public void Insertar(ClsCliente obj)
        {
            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("SP_INSERTAR_CLIENTE", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Nombres",   obj.Nombres);
                cmd.Parameters.AddWithValue("@Apellidos", obj.Apellidos);
                cmd.Parameters.AddWithValue("@Documento", obj.Documento);
                cmd.Parameters.AddWithValue("@Telefono",  obj.Telefono);
                cmd.Parameters.AddWithValue("@Email",     obj.Email);
                cmd.Parameters.AddWithValue("@Direccion", obj.Direccion);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Actualizar(ClsCliente obj)
        {
            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("SP_ACTUALIZAR_CLIENTE", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdCliente",  obj.IdCliente);
                cmd.Parameters.AddWithValue("@Nombres",    obj.Nombres);
                cmd.Parameters.AddWithValue("@Apellidos",  obj.Apellidos);
                cmd.Parameters.AddWithValue("@Documento",  obj.Documento);
                cmd.Parameters.AddWithValue("@Telefono",   obj.Telefono);
                cmd.Parameters.AddWithValue("@Email",      obj.Email);
                cmd.Parameters.AddWithValue("@Direccion",  obj.Direccion);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Eliminar(int idCliente)
        {
            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("SP_ELIMINAR_CLIENTE", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdCliente", idCliente);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
