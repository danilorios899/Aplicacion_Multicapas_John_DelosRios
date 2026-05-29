using System.Data;
using System.Data.SqlClient;
using CapaEntidades;

namespace CapaDatos
{
    public class ClsDatosEmpleado
    {
        private ClsConexion conexion = new ClsConexion();

        public DataTable Listar()
        {
            DataTable dt = new DataTable();
            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("SP_LISTAR_EMPLEADOS", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                new SqlDataAdapter(cmd).Fill(dt);
            }
            return dt;
        }

        public ClsEmpleado Buscar(int idEmpleado)
        {
            ClsEmpleado obj = null;
            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("SP_BUSCAR_EMPLEADO", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdEmpleado", idEmpleado);
                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    obj = new ClsEmpleado
                    {
                        IdEmpleado = (int)dr["IdEmpleado"],
                        Nombres    = dr["Nombres"].ToString(),
                        Apellidos  = dr["Apellidos"].ToString(),
                        Documento  = dr["Documento"].ToString(),
                        Telefono   = dr["Telefono"].ToString(),
                        Email      = dr["Email"].ToString(),
                        Cargo      = dr["Cargo"].ToString(),
                        Estado     = (bool)dr["Estado"]
                    };
                }
            }
            return obj;
        }

        public void Insertar(ClsEmpleado obj)
        {
            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("SP_INSERTAR_EMPLEADO", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Nombres",   obj.Nombres);
                cmd.Parameters.AddWithValue("@Apellidos", obj.Apellidos);
                cmd.Parameters.AddWithValue("@Documento", obj.Documento);
                cmd.Parameters.AddWithValue("@Telefono",  obj.Telefono);
                cmd.Parameters.AddWithValue("@Email",     obj.Email);
                cmd.Parameters.AddWithValue("@Cargo",     obj.Cargo);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Actualizar(ClsEmpleado obj)
        {
            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("SP_ACTUALIZAR_EMPLEADO", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdEmpleado", obj.IdEmpleado);
                cmd.Parameters.AddWithValue("@Nombres",    obj.Nombres);
                cmd.Parameters.AddWithValue("@Apellidos",  obj.Apellidos);
                cmd.Parameters.AddWithValue("@Documento",  obj.Documento);
                cmd.Parameters.AddWithValue("@Telefono",   obj.Telefono);
                cmd.Parameters.AddWithValue("@Email",      obj.Email);
                cmd.Parameters.AddWithValue("@Cargo",      obj.Cargo);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Eliminar(int idEmpleado)
        {
            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("SP_ELIMINAR_EMPLEADO", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdEmpleado", idEmpleado);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
