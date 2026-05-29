using System;
using System.Windows.Forms;
using CapaEntidades;
using CapaNegocio;

namespace CapaPresentacion
{
    public partial class FrmClientes : Form
    {
        private int _idCliente;
        private ClsNegocioCliente negocio = new ClsNegocioCliente();

        public FrmClientes(int idCliente) { InitializeComponent(); _idCliente = idCliente; }

        private void FrmClientes_Load(object sender, EventArgs e)
        {
            this.Text = _idCliente > 0 ? "Editar Cliente" : "Nuevo Cliente";
            if (_idCliente > 0) CargarDatos();
        }

        private void CargarDatos()
        {
            ClsCliente c = negocio.Buscar(_idCliente);
            if (c != null) { txtNombres.Text=c.Nombres; txtApellidos.Text=c.Apellidos; txtDocumento.Text=c.Documento; txtTelefono.Text=c.Telefono; txtEmail.Text=c.Email; txtDireccion.Text=c.Direccion; }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombres.Text))   { MessageBox.Show("El nombre es requerido.");   return; }
            if (string.IsNullOrWhiteSpace(txtApellidos.Text)) { MessageBox.Show("El apellido es requerido."); return; }
            if (string.IsNullOrWhiteSpace(txtDocumento.Text)) { MessageBox.Show("El documento es requerido."); return; }
            try
            {
                ClsCliente c = new ClsCliente { IdCliente=_idCliente, Nombres=txtNombres.Text.Trim(), Apellidos=txtApellidos.Text.Trim(), Documento=txtDocumento.Text.Trim(), Telefono=txtTelefono.Text.Trim(), Email=txtEmail.Text.Trim(), Direccion=txtDireccion.Text.Trim() };
                string r = _idCliente == 0 ? negocio.Insertar(c) : negocio.Actualizar(c);
                if (r == "OK") { MessageBox.Show("Cliente guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information); this.Close(); }
                else MessageBox.Show(r, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnCancelar_Click(object sender, EventArgs e) => this.Close();
    }
}
