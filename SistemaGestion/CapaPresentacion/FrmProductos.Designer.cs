using System.Drawing;
using System.Windows.Forms;

namespace CapaPresentacion
{
    partial class FrmProductos
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            this.lblTitulo=new Label(); this.lblNombre=new Label(); this.lblDescripcion=new Label();
            this.lblPrecio=new Label(); this.lblStock=new Label(); this.lblCategoria=new Label();
            this.txtNombre=new TextBox(); this.txtDescripcion=new TextBox();
            this.txtPrecio=new TextBox(); this.txtStock=new TextBox();
            this.cmbCategoria=new ComboBox();
            this.btnGuardar=new Button(); this.btnCancelar=new Button();
            this.SuspendLayout();

            this.Text="Producto"; this.Size=new Size(480,400); this.StartPosition=FormStartPosition.CenterParent;
            this.FormBorderStyle=FormBorderStyle.FixedDialog; this.MaximizeBox=false;
            this.BackColor=Color.FromArgb(30,30,47);
            this.Load+=new System.EventHandler(this.FrmProductos_Load);

            this.lblTitulo.Text="DATOS DEL PRODUCTO"; this.lblTitulo.Font=new Font("Segoe UI",13,FontStyle.Bold);
            this.lblTitulo.ForeColor=Color.White; this.lblTitulo.Location=new Point(120,15); this.lblTitulo.Size=new Size(250,28);

            int y=60;
            SetLbl(lblNombre,"Nombre:",y);      SetTxt(txtNombre,y);      y+=45;
            SetLbl(lblDescripcion,"Descripción:",y); SetTxt(txtDescripcion,y); y+=45;
            SetLbl(lblPrecio,"Precio:",y);      SetTxt(txtPrecio,y);      y+=45;
            SetLbl(lblStock,"Stock:",y);        SetTxt(txtStock,y);       y+=45;
            SetLbl(lblCategoria,"Categoría:",y);

            this.cmbCategoria.Location=new System.Drawing.Point(150,y); this.cmbCategoria.Size=new System.Drawing.Size(280,23);
            this.cmbCategoria.DropDownStyle=ComboBoxStyle.DropDownList;

            this.btnGuardar.Text="Guardar"; this.btnGuardar.Location=new Point(100,330); this.btnGuardar.Size=new Size(100,35);
            this.btnGuardar.BackColor=Color.FromArgb(99,102,241); this.btnGuardar.ForeColor=Color.White; this.btnGuardar.FlatStyle=FlatStyle.Flat;
            this.btnGuardar.Click+=new System.EventHandler(this.btnGuardar_Click);

            this.btnCancelar.Text="Cancelar"; this.btnCancelar.Location=new Point(220,330); this.btnCancelar.Size=new Size(100,35);
            this.btnCancelar.BackColor=Color.FromArgb(239,68,68); this.btnCancelar.ForeColor=Color.White; this.btnCancelar.FlatStyle=FlatStyle.Flat;
            this.btnCancelar.Click+=new System.EventHandler(this.btnCancelar_Click);

            this.Controls.AddRange(new Control[]{ lblTitulo, lblNombre,txtNombre, lblDescripcion,txtDescripcion, lblPrecio,txtPrecio, lblStock,txtStock, lblCategoria,cmbCategoria, btnGuardar,btnCancelar });
            this.ResumeLayout(false);
        }

        private void SetLbl(Label l, string t, int y) { l.Text=t; l.ForeColor=Color.White; l.Location=new System.Drawing.Point(30,y+3); l.Size=new System.Drawing.Size(110,23); }
        private void SetTxt(TextBox t, int y) { t.Location=new System.Drawing.Point(150,y); t.Size=new System.Drawing.Size(280,23); }

        private Label lblTitulo,lblNombre,lblDescripcion,lblPrecio,lblStock,lblCategoria;
        private TextBox txtNombre,txtDescripcion,txtPrecio,txtStock;
        private ComboBox cmbCategoria;
        private Button btnGuardar,btnCancelar;
    }
}
