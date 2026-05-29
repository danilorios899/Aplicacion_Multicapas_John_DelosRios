using System;
using System.Windows.Forms;
using CapaNegocio;

namespace CapaPresentacion
{
    public partial class FrmListaProductos : Form
    {
        private ClsNegocioProducto negocio = new ClsNegocioProducto();

        public FrmListaProductos() { InitializeComponent(); }

        private void FrmListaProductos_Load(object sender, EventArgs e) => CargarDatos();

        private void CargarDatos()
        {
            try { dgvProductos.DataSource = negocio.Listar(); }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnNuevo_Click(object sender, EventArgs e) { new FrmProductos(0).ShowDialog(); CargarDatos(); }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.SelectedRows.Count == 0) { MessageBox.Show("Seleccione un producto."); return; }
            int id = Convert.ToInt32(dgvProductos.SelectedRows[0].Cells["IdProducto"].Value);
            new FrmProductos(id).ShowDialog();
            CargarDatos();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.SelectedRows.Count == 0) { MessageBox.Show("Seleccione un producto."); return; }
            if (MessageBox.Show("¿Eliminar este producto?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                int id = Convert.ToInt32(dgvProductos.SelectedRows[0].Cells["IdProducto"].Value);
                negocio.Eliminar(id);
                CargarDatos();
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string filtro = txtBuscar.Text.Trim();
            var dt = negocio.Listar();
            if (!string.IsNullOrEmpty(filtro))
                dt.DefaultView.RowFilter = $"Nombre LIKE '%{filtro}%' OR Categoria LIKE '%{filtro}%'";
            dgvProductos.DataSource = dt;
        }

        private void btnSalir_Click(object sender, EventArgs e) => this.Close();
    }
}
