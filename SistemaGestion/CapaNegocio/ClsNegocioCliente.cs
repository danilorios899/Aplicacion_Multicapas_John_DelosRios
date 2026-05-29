using System.Data;
using CapaDatos;
using CapaEntidades;

namespace CapaNegocio
{
    public class ClsNegocioCliente
    {
        private ClsDatosCliente datos = new ClsDatosCliente();

        public DataTable Listar() => datos.Listar();

        public ClsCliente Buscar(int id) => datos.Buscar(id);

        public string Insertar(ClsCliente obj)
        {
            if (string.IsNullOrWhiteSpace(obj.Nombres))   return "El nombre es requerido.";
            if (string.IsNullOrWhiteSpace(obj.Apellidos)) return "El apellido es requerido.";
            if (string.IsNullOrWhiteSpace(obj.Documento)) return "El documento es requerido.";
            datos.Insertar(obj);
            return "OK";
        }

        public string Actualizar(ClsCliente obj)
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
