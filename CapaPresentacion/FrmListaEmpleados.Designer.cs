using System.Drawing;
using System.Windows.Forms;

namespace CapaPresentacion
{
    partial class FrmListaEmpleados
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitulo    = new Label();
            this.txtBuscar    = new TextBox();
            this.btnBuscar    = new Button();
            this.btnNuevo     = new Button();
            this.btnEditar    = new Button();
            this.btnEliminar  = new Button();
            this.btnSalir     = new Button();
            this.dgvEmpleados = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvEmpleados).BeginInit();
            this.SuspendLayout();

            this.Text          = "Lista de Empleados";
            this.Size          = new Size(900, 550);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor     = Color.FromArgb(30, 30, 47);
            this.Load         += new System.EventHandler(this.FrmListaEmpleados_Load);

            this.lblTitulo.Text      = "GESTIÓN DE EMPLEADOS";
            this.lblTitulo.Font      = new Font("Segoe UI", 14, FontStyle.Bold);
            this.lblTitulo.ForeColor = Color.White;
            this.lblTitulo.Location  = new Point(300, 15);
            this.lblTitulo.Size      = new Size(300, 30);

            this.txtBuscar.Location    = new Point(20, 60);
            this.txtBuscar.Size        = new Size(250, 23);
            this.txtBuscar.PlaceholderText = "Buscar por nombre, apellido o documento...";

            MakeButton(btnBuscar,   "Buscar",   290, 58, Color.FromArgb(59, 130, 246));
            btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);

            MakeButton(btnNuevo,    "Nuevo",    20,  460, Color.FromArgb(34, 197, 94));
            btnNuevo.Click  += new System.EventHandler(this.btnNuevo_Click);

            MakeButton(btnEditar,   "Editar",   130, 460, Color.FromArgb(99, 102, 241));
            btnEditar.Click += new System.EventHandler(this.btnEditar_Click);

            MakeButton(btnEliminar, "Eliminar", 240, 460, Color.FromArgb(239, 68, 68));
            btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);

            MakeButton(btnSalir,    "Salir",    780, 460, Color.FromArgb(107, 114, 128));
            btnSalir.Click  += new System.EventHandler(this.btnSalir_Click);

            this.dgvEmpleados.Location            = new Point(20, 100);
            this.dgvEmpleados.Size                = new Size(850, 340);
            this.dgvEmpleados.SelectionMode        = DataGridViewSelectionMode.FullRowSelect;
            this.dgvEmpleados.MultiSelect          = false;
            this.dgvEmpleados.ReadOnly             = true;
            this.dgvEmpleados.AllowUserToAddRows   = false;
            this.dgvEmpleados.BackgroundColor      = Color.FromArgb(20, 20, 35);
            this.dgvEmpleados.ForeColor            = Color.White;
            this.dgvEmpleados.GridColor            = Color.FromArgb(60, 60, 80);
            this.dgvEmpleados.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(99, 102, 241);
            this.dgvEmpleados.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            this.dgvEmpleados.AutoSizeColumnsMode  = DataGridViewAutoSizeColumnsMode.Fill;

            this.Controls.AddRange(new Control[] {
                lblTitulo, txtBuscar, btnBuscar,
                dgvEmpleados, btnNuevo, btnEditar, btnEliminar, btnSalir
            });
            ((System.ComponentModel.ISupportInitialize)dgvEmpleados).EndInit();
            this.ResumeLayout(false);
        }

        private void MakeButton(Button btn, string text, int x, int y, Color color)
        {
            btn.Text      = text;
            btn.Location  = new System.Drawing.Point(x, y);
            btn.Size      = new System.Drawing.Size(100, 35);
            btn.BackColor = color;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
        }

        private Label       lblTitulo;
        private TextBox     txtBuscar;
        private Button      btnBuscar, btnNuevo, btnEditar, btnEliminar, btnSalir;
        private DataGridView dgvEmpleados;
    }
}
