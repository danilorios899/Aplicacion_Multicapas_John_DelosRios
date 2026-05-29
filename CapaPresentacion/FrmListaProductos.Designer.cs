using System.Drawing;
using System.Windows.Forms;

namespace CapaPresentacion
{
    partial class FrmListaProductos
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            this.lblTitulo   = new Label();
            this.txtBuscar   = new TextBox();
            this.btnBuscar   = new Button();
            this.btnNuevo    = new Button();
            this.btnEditar   = new Button();
            this.btnEliminar = new Button();
            this.btnSalir    = new Button();
            this.dgvProductos = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
            this.SuspendLayout();

            this.Text="Lista de Productos"; this.Size=new Size(900,550);
            this.StartPosition=FormStartPosition.CenterParent;
            this.BackColor=Color.FromArgb(30,30,47);
            this.Load+=new System.EventHandler(this.FrmListaProductos_Load);

            this.lblTitulo.Text="GESTIÓN DE PRODUCTOS"; this.lblTitulo.Font=new Font("Segoe UI",14,FontStyle.Bold);
            this.lblTitulo.ForeColor=Color.White; this.lblTitulo.Location=new Point(290,15); this.lblTitulo.Size=new Size(300,30);

            this.txtBuscar.Location=new Point(20,60); this.txtBuscar.Size=new Size(250,23);
            this.txtBuscar.PlaceholderText="Buscar por nombre o categoría...";

            MakeBtn(btnBuscar,  "Buscar",  290, 58, Color.FromArgb(59,130,246));  btnBuscar.Click  +=new System.EventHandler(this.btnBuscar_Click);
            MakeBtn(btnNuevo,   "Nuevo",    20,460, Color.FromArgb(34,197,94));    btnNuevo.Click   +=new System.EventHandler(this.btnNuevo_Click);
            MakeBtn(btnEditar,  "Editar",  130,460, Color.FromArgb(99,102,241));   btnEditar.Click  +=new System.EventHandler(this.btnEditar_Click);
            MakeBtn(btnEliminar,"Eliminar",240,460, Color.FromArgb(239,68,68));    btnEliminar.Click+=new System.EventHandler(this.btnEliminar_Click);
            MakeBtn(btnSalir,   "Salir",   780,460, Color.FromArgb(107,114,128));  btnSalir.Click   +=new System.EventHandler(this.btnSalir_Click);

            this.dgvProductos.Location=new Point(20,100); this.dgvProductos.Size=new Size(850,340);
            this.dgvProductos.SelectionMode=DataGridViewSelectionMode.FullRowSelect;
            this.dgvProductos.MultiSelect=false; this.dgvProductos.ReadOnly=true; this.dgvProductos.AllowUserToAddRows=false;
            this.dgvProductos.BackgroundColor=Color.FromArgb(20,20,35); this.dgvProductos.ForeColor=Color.White;
            this.dgvProductos.ColumnHeadersDefaultCellStyle.BackColor=Color.FromArgb(99,102,241);
            this.dgvProductos.ColumnHeadersDefaultCellStyle.ForeColor=Color.White;
            this.dgvProductos.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;

            this.Controls.AddRange(new Control[]{ lblTitulo,txtBuscar,btnBuscar,dgvProductos,btnNuevo,btnEditar,btnEliminar,btnSalir });
            ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
            this.ResumeLayout(false);
        }

        private void MakeBtn(Button b, string t, int x, int y, Color c) { b.Text=t; b.Location=new System.Drawing.Point(x,y); b.Size=new System.Drawing.Size(100,35); b.BackColor=c; b.ForeColor=Color.White; b.FlatStyle=FlatStyle.Flat; }

        private Label lblTitulo; private TextBox txtBuscar;
        private Button btnBuscar,btnNuevo,btnEditar,btnEliminar,btnSalir;
        private DataGridView dgvProductos;
    }
}
