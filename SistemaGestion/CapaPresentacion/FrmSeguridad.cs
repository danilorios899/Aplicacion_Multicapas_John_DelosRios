using System;
using System.Windows.Forms;
using CapaEntidades;
using CapaNegocio;

namespace CapaPresentacion
{
    public partial class FrmSeguridad : Form
    {
        private ClsSeguridad _usuario;

        public FrmSeguridad(ClsSeguridad usuario)
        {
            InitializeComponent();
            _usuario = usuario;
        }

        private void FrmSeguridad_Load(object sender, EventArgs e)
        {
            txtUsuario.Text = _usuario.Usuario;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNuevoPassword.Text))
            {
                MessageBox.Show("Ingrese la nueva contraseña.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (txtNuevoPassword.Text != txtConfirmar.Text)
            {
                MessageBox.Show("Las contraseñas no coinciden.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                _usuario.Usuario  = txtUsuario.Text.Trim();
                _usuario.Password = txtNuevoPassword.Text.Trim();

                ClsNegocioSeguridad negocio = new ClsNegocioSeguridad();
                string resultado = negocio.Actualizar(_usuario);

                if (resultado == "OK")
                    MessageBox.Show("Datos actualizados correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show(resultado, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
