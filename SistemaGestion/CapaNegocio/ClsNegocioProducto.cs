using System.Data;
using CapaDatos;
using CapaEntidades;

namespace CapaNegocio
{
    public class ClsNegocioProducto
    {
        private ClsDatosProducto datos = new ClsDatosProducto();

        public DataTable Listar() => datos.Listar();

        public DataTable ListarCategorias() => datos.ListarCategorias();

        public ClsProducto Buscar(int id) => datos.Buscar(id);

        public string Insertar(ClsProducto obj)
        {
            if (string.IsNullOrWhiteSpace(obj.Nombre)) return "El nombre del producto es requerido.";
            if (obj.Precio < 0) return "El precio no puede ser negativo.";
            if (obj.Stock < 0)  return "El stock no puede ser negativo.";
            datos.Insertar(obj);
            return "OK";
        }

        public string Actualizar(ClsProducto obj)
        {
            if (string.IsNullOrWhiteSpace(obj.Nombre)) return "El nombre del producto es requerido.";
            if (obj.Precio < 0) return "El precio no puede ser negativo.";
            if (obj.Stock < 0)  return "El stock no puede ser negativo.";
            datos.Actualizar(obj);
            return "OK";
        }

        public void Eliminar(int id) => datos.Eliminar(id);
    }
}
