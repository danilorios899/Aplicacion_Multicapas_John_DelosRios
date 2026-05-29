using System.Data;
using CapaDatos;
using CapaEntidades;

namespace CapaNegocio
{
    public class ClsNegocioEmpleado
    {
        private ClsDatosEmpleado datos = new ClsDatosEmpleado();

        public DataTable Listar() => datos.Listar();

        public ClsEmpleado Buscar(int id) => datos.Buscar(id);

        public string Insertar(ClsEmpleado obj)
        {
            if (string.IsNullOrWhiteSpace(obj.Nombres))   return "El nombre es requerido.";
            if (string.IsNullOrWhiteSpace(obj.Apellidos)) return "El apellido es requerido.";
            if (string.IsNullOrWhiteSpace(obj.Documento)) return "El documento es requerido.";
            datos.Insertar(obj);
            return "OK";
        }

        public string Actualizar(ClsEmpleado obj)
        {
            if (string.IsNullOrWhiteSpace(obj.Nombres))   return "El nombre es requerido.";
            if (string.IsNullOrWhiteSpace(obj.Apellidos)) return "El apellido es requerido.";
            if (string.IsNullOrWhiteSpace(obj.Documento)) return "El documento es requerido.";
            datos.Actualizar(obj);
            return "OK";
        }

        public void Eliminar(int id) => datos.Eliminar(id);
    }
}
