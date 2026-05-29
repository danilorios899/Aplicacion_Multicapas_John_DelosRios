using System.Drawing;
using System.Windows.Forms;

namespace CapaPresentacion
{
    partial class FrmPrincipal
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.menuStrip1                   = new MenuStrip();
            this.modulosToolStripMenuItem     = new ToolStripMenuItem();
            this.empleadosToolStripMenuItem   = new ToolStripMenuItem();
            this.clientesToolStripMenuItem    = new ToolStripMenuItem();
            this.productosToolStripMenuItem   = new ToolStripMenuItem();
            this.seguridadToolStripMenuItem   = new ToolStripMenuItem();
            this.salirToolStripMenuItem       = new ToolStripMenuItem();
            this.lblBienvenido                = new Label();
            this.SuspendLayout();

            // Formulario MDI
            this.Text            = "Sistema de Gestión - Herramientas de Programación III";
            this.WindowState     = FormWindowState.Maximized;
            this.IsMdiContainer  = true;
            this.BackColor       = Color.FromArgb(20, 20, 35);
            this.MainMenuStrip   = this.menuStrip1;
            this.Load           += new System.EventHandler(this.FrmPrincipal_Load);

            // menuStrip1
            this.menuStrip1.BackColor = Color.FromArgb(30, 30, 47);
            this.menuStrip1.ForeColor = Color.White;
            this.menuStrip1.Items.AddRange(new ToolStripItem[] { modulosToolStripMenuItem, salirToolStripMenuItem });

            // modulosToolStripMenuItem
            this.modulosToolStripMenuItem.Text = "Módulos";
            this.modulosToolStripMenuItem.ForeColor = Color.White;
            this.modulosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
                empleadosToolStripMenuItem,
                clientesToolStripMenuItem,
                productosToolStripMenuItem,
                seguridadToolStripMenuItem
            });

            this.empleadosToolStripMenuItem.Text   = "Empleados";
            this.empleadosToolStripMenuItem.Click += new System.EventHandler(this.empleadosToolStripMenuItem_Click);

            this.clientesToolStripMenuItem.Text   = "Clientes";
            this.clientesToolStripMenuItem.Click += new System.EventHandler(this.clientesToolStripMenuItem_Click);

            this.productosToolStripMenuItem.Text   = "Productos";
            this.productosToolStripMenuItem.Click += new System.EventHandler(this.productosToolStripMenuItem_Click);

            this.seguridadToolStripMenuItem.Text   = "Seguridad";
            this.seguridadToolStripMenuItem.Click += new System.EventHandler(this.seguridadToolStripMenuItem_Click);

            this.salirToolStripMenuItem.Text      = "Salir";
            this.salirToolStripMenuItem.ForeColor = Color.White;
            this.salirToolStripMenuItem.Click    += new System.EventHandler(this.salirToolStripMenuItem_Click);

            // lblBienvenido
            this.lblBienvenido.ForeColor  = Color.White;
            this.lblBienvenido.Font       = new Font("Segoe UI", 10);
            this.lblBienvenido.Location   = new Point(10, 35);
            this.lblBienvenido.Size       = new Size(600, 25);

            this.Controls.AddRange(new Control[] { menuStrip1, lblBienvenido });
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private MenuStrip        menuStrip1;
        private ToolStripMenuItem modulosToolStripMenuItem, empleadosToolStripMenuItem;
        private ToolStripMenuItem clientesToolStripMenuItem, productosToolStripMenuItem;
        private ToolStripMenuItem seguridadToolStripMenuItem, salirToolStripMenuItem;
        private Label lblBienvenido;
    }
}
