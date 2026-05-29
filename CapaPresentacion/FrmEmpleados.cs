using System;
using System.Windows.Forms;
using CapaEntidades;
using CapaNegocio;

namespace CapaPresentacion
{
    public partial class FrmEmpleados : Form
    {
        private int _idEmpleado;
        private ClsNegocioEmpleado negocio = new ClsNegocioEmpleado();

        public FrmEmpleados(int idEmpleado)
        {
            InitializeComponent();
            _idEmpleado = idEmpleado;
        }

        private void FrmEmpleados_Load(object sender, EventArgs e)
        {
            if (_idEmpleado > 0)
            {
                this.Text = "Editar Empleado";
                CargarDatos();
            }
            else
            {
                this.Text = "Nuevo Empleado";
            }
        }

        private void CargarDatos()
        {
            ClsEmpleado emp = negocio.Buscar(_idEmpleado);
            if (emp != null)
            {
                txtNombres.Text   = emp.Nombres;
                txtApellidos.Text = emp.Apellidos;
                txtDocumento.Text = emp.Documento;
                txtTelefono.Text  = emp.Telefono;
                txtEmail.Text     = emp.Email;
                txtCargo.Text     = emp.Cargo;
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!Validar()) return;

            try
            {
                ClsEmpleado emp = new ClsEmpleado
                {
                    IdEmpleado = _idEmpleado,
                    Nombres    = txtNombres.Text.Trim(),
                    Apellidos  = txtApellidos.Text.Trim(),
                    Documento  = txtDocumento.Text.Trim(),
                    Telefono   = txtTelefono.Text.Trim(),
                    Email      = txtEmail.Text.Trim(),
                    Cargo      = txtCargo.Text.Trim()
                };

                string resultado = _idEmpleado == 0 ? negocio.Insertar(emp) : negocio.Actualizar(emp);

                if (resultado == "OK")
                {
                    MessageBox.Show("Empleado guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show(resultado, "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool Validar()
        {
            if (string.IsNullOrWhiteSpace(txtNombres.Text))   { MessageBox.Show("El nombre es requerido.");   txtNombres.Focus();   return false; }
            if (string.IsNullOrWhiteSpace(txtApellidos.Text)) { MessageBox.Show("El apellido es requerido."); txtApellidos.Focus(); return false; }
            if (string.IsNullOrWhiteSpace(txtDocumento.Text)) { MessageBox.Show("El documento es requerido."); txtDocumento.Focus(); return false; }
            return true;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
