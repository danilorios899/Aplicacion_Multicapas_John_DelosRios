using System;
using System.Windows.Forms;
using CapaEntidades;

namespace CapaPresentacion
{
    public partial class FrmPrincipal : Form
    {
        private ClsSeguridad _usuarioActual;

        public FrmPrincipal(ClsSeguridad usuario)
        {
            InitializeComponent();
            _usuarioActual = usuario;
        }

        private void FrmPrincipal_Load(object sender, EventArgs e)
        {
            lblBienvenido.Text = $"Bienvenido: {_usuarioActual.Nombre} | Perfil: {_usuarioActual.Perfil}";
        }

        private void empleadosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmListaEmpleados());
        }

        private void clientesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmListaClientes());
        }

        private void productosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmListaProductos());
        }

        private void seguridadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmSeguridad(_usuarioActual));
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Desea cerrar sesión?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                new FrmLogin().Show();
                this.Close();
            }
        }

        private void AbrirFormulario(Form form)
        {
            form.MdiParent = this;
            form.Show();
        }
    }
}
