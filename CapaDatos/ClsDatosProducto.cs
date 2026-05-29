using System.Data;
using System.Data.SqlClient;
using CapaEntidades;

namespace CapaDatos
{
    public class ClsDatosProducto
    {
        private ClsConexion conexion = new ClsConexion();

        public DataTable Listar()
        {
            DataTable dt = new DataTable();
            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("SP_LISTAR_PRODUCTOS", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                new SqlDataAdapter(cmd).Fill(dt);
            }
            return dt;
        }

        public DataTable ListarCategorias()
        {
            DataTable dt = new DataTable();
            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("SP_LISTAR_CATEGORIAS", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                new SqlDataAdapter(cmd).Fill(dt);
            }
            return dt;
        }

        public ClsProducto Buscar(int idProducto)
        {
            ClsProducto obj = null;
            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("SP_BUSCAR_PRODUCTO", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdProducto", idProducto);
                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    obj = new ClsProducto
                    {
                        IdProducto  = (int)dr["IdProducto"],
                        Nombre      = dr["Nombre"].ToString(),
                        Descripcion = dr["Descripcion"].ToString(),
                        Precio      = (decimal)dr["Precio"],
                        Stock       = (int)dr["Stock"],
                        IdCategoria = dr["IdCategoria"] == System.DBNull.Value ? 0 : (int)dr["IdCategoria"],
                        Categoria   = dr["Categoria"].ToString(),
                        Estado      = (bool)dr["Estado"]
                    };
                }
            }
            return obj;
        }

        public void Insertar(ClsProducto obj)
        {
            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("SP_INSERTAR_PRODUCTO", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Nombre",      obj.Nombre);
                cmd.Parameters.AddWithValue("@Descripcion", obj.Descripcion);
                cmd.Parameters.AddWithValue("@Precio",      obj.Precio);
                cmd.Parameters.AddWithValue("@Stock",       obj.Stock);
                cmd.Parameters.AddWithValue("@IdCategoria", obj.IdCategoria);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Actualizar(ClsProducto obj)
        {
            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("SP_ACTUALIZAR_PRODUCTO", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdProducto",  obj.IdProducto);
                cmd.Parameters.AddWithValue("@Nombre",      obj.Nombre);
                cmd.Parameters.AddWithValue("@Descripcion", obj.Descripcion);
                cmd.Parameters.AddWithValue("@Precio",      obj.Precio);
                cmd.Parameters.AddWithValue("@Stock",       obj.Stock);
                cmd.Parameters.AddWithValue("@IdCategoria", obj.IdCategoria);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Eliminar(int idProducto)
        {
            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("SP_ELIMINAR_PRODUCTO", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdProducto", idProducto);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
