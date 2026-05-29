using System;
using System.Windows.Forms;
using CapaNegocio;

namespace CapaPresentacion
{
    public partial class FrmListaClientes : Form
    {
        private ClsNegocioCliente negocio = new ClsNegocioCliente();

        public FrmListaClientes() { InitializeComponent(); }

        private void FrmListaClientes_Load(object sender, EventArgs e) => CargarDatos();

        private void CargarDatos()
        {
            try { dgvClientes.DataSource = negocio.Listar(); }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            new FrmClientes(0).ShowDialog();
            CargarDatos();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvClientes.SelectedRows.Count == 0) { MessageBox.Show("Seleccione un cliente."); return; }
            int id = Convert.ToInt32(dgvClientes.SelectedRows[0].Cells["IdCliente"].Value);
            new FrmClientes(id).ShowDialog();
            CargarDatos();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvClientes.SelectedRows.Count == 0) { MessageBox.Show("Seleccione un cliente."); return; }
            if (MessageBox.Show("¿Eliminar este cliente?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                int id = Convert.ToInt32(dgvClientes.SelectedRows[0].Cells["IdCliente"].Value);
                negocio.Eliminar(id);
                CargarDatos();
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string filtro = txtBuscar.Text.Trim();
            var dt = negocio.Listar();
            if (!string.IsNullOrEmpty(filtro))
                dt.DefaultView.RowFilter = $"Nombres LIKE '%{filtro}%' OR Apellidos LIKE '%{filtro}%' OR Documento LIKE '%{filtro}%'";
            dgvClientes.DataSource = dt;
        }

        private void btnSalir_Click(object sender, EventArgs e) => this.Close();
    }
}
