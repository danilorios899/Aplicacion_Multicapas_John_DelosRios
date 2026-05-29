using System;
using System.Data;
using System.Windows.Forms;
using CapaEntidades;
using CapaNegocio;

namespace CapaPresentacion
{
    public partial class FrmProductos : Form
    {
        private int _idProducto;
        private ClsNegocioProducto negocio = new ClsNegocioProducto();

        public FrmProductos(int idProducto) { InitializeComponent(); _idProducto = idProducto; }

        private void FrmProductos_Load(object sender, EventArgs e)
        {
            this.Text = _idProducto > 0 ? "Editar Producto" : "Nuevo Producto";
            CargarCategorias();
            if (_idProducto > 0) CargarDatos();
        }

        private void CargarCategorias()
        {
            DataTable dt = negocio.ListarCategorias();
            cmbCategoria.DataSource    = dt;
            cmbCategoria.DisplayMember = "Nombre";
            cmbCategoria.ValueMember   = "IdCategoria";
        }

        private void CargarDatos()
        {
            ClsProducto p = negocio.Buscar(_idProducto);
            if (p != null)
            {
                txtNombre.Text      = p.Nombre;
                txtDescripcion.Text = p.Descripcion;
                txtPrecio.Text      = p.Precio.ToString("F2");
                txtStock.Text       = p.Stock.ToString();
                cmbCategoria.SelectedValue = p.IdCategoria;
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text)) { MessageBox.Show("El nombre es requerido."); return; }
            if (!decimal.TryParse(txtPrecio.Text, out decimal precio)) { MessageBox.Show("Precio inválido."); return; }
            if (!int.TryParse(txtStock.Text, out int stock)) { MessageBox.Show("Stock inválido."); return; }

            try
            {
                ClsProducto p = new ClsProducto
                {
                    IdProducto  = _idProducto,
                    Nombre      = txtNombre.Text.Trim(),
                    Descripcion = txtDescripcion.Text.Trim(),
                    Precio      = precio,
                    Stock       = stock,
                    IdCategoria = cmbCategoria.SelectedValue != null ? (int)cmbCategoria.SelectedValue : 0
                };
                string r = _idProducto == 0 ? negocio.Insertar(p) : negocio.Actualizar(p);
                if (r == "OK") { MessageBox.Show("Producto guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information); this.Close(); }
                else MessageBox.Show(r, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnCancelar_Click(object sender, EventArgs e) => this.Close();
    }
}
