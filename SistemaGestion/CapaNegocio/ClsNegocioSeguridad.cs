using System.Data;
using CapaDatos;
using CapaEntidades;

namespace CapaNegocio
{
    public class ClsNegocioSeguridad
    {
        private ClsDatosSeguridad datos = new ClsDatosSeguridad();

        public ClsSeguridad Login(string usuario, string password)
        {
            return datos.Login(usuario, password);
        }

        public DataTable Listar()
        {
            return datos.Listar();
        }

        public string Actualizar(ClsSeguridad obj)
        {
            if (string.IsNullOrWhiteSpace(obj.Usuario)) return "El usuario es requerido.";
            if (string.IsNullOrWhiteSpace(obj.Password)) return "La contraseña es requerida.";
            datos.Actualizar(obj);
            return "OK";
        }
    }
}
