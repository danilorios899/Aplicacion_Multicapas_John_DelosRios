using System.Data.SqlClient;

namespace CapaDatos
{
    public class ClsConexion
    {
        // IMPORTANTE: Cambia el Data Source por el nombre de tu instancia SQL Server
        // Ejemplo: "DESKTOP-XXXXX\\SQLEXPRESS" o "localhost\\SQLEXPRESS"
        private string cadenaConexion = "Data Source=localhost\\SQLEXPRESS01;Initial Catalog=SistemaGestion;Integrated Security=True;Encrypt=False;";

        public SqlConnection ObtenerConexion()
        {
            return new SqlConnection(cadenaConexion);
        }
    }
}
