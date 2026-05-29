using System.Drawing;
using System.Windows.Forms;

namespace CapaPresentacion
{
    partial class FrmClientes
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            this.lblTitulo=new Label(); this.lblNombres=new Label(); this.lblApellidos=new Label();
            this.lblDocumento=new Label(); this.lblTelefono=new Label(); this.lblEmail=new Label(); this.lblDireccion=new Label();
            this.txtNombres=new TextBox(); this.txtApellidos=new TextBox(); this.txtDocumento=new TextBox();
            this.txtTelefono=new TextBox(); this.txtEmail=new TextBox(); this.txtDireccion=new TextBox();
            this.btnGuardar=new Button(); this.btnCancelar=new Button();
            this.SuspendLayout();

            this.Text="Cliente"; this.Size=new Size(480,450); this.StartPosition=FormStartPosition.CenterParent;
            this.FormBorderStyle=FormBorderStyle.FixedDialog; this.MaximizeBox=false;
            this.BackColor=Color.FromArgb(30,30,47);
            this.Load+=new System.EventHandler(this.FrmClientes_Load);

            this.lblTitulo.Text="DATOS DEL CLIENTE"; this.lblTitulo.Font=new Font("Segoe UI",13,FontStyle.Bold);
            this.lblTitulo.ForeColor=Color.White; this.lblTitulo.Location=new Point(120,15); this.lblTitulo.Size=new Size(250,28);

            int y=60;
            SetLbl(lblNombres,"Nombres:",y); SetTxt(txtNombres,y); y+=45;
            SetLbl(lblApellidos,"Apellidos:",y); SetTxt(txtApellidos,y); y+=45;
            SetLbl(lblDocumento,"Documento:",y); SetTxt(txtDocumento,y); y+=45;
            SetLbl(lblTelefono,"Teléfono:",y); SetTxt(txtTelefono,y); y+=45;
            SetLbl(lblEmail,"Email:",y); SetTxt(txtEmail,y); y+=45;
            SetLbl(lblDireccion,"Dirección:",y); SetTxt(txtDireccion,y);

            this.btnGuardar.Text="Guardar"; this.btnGuardar.Location=new Point(100,385); this.btnGuardar.Size=new Size(100,35);
            this.btnGuardar.BackColor=Color.FromArgb(99,102,241); this.btnGuardar.ForeColor=Color.White; this.btnGuardar.FlatStyle=FlatStyle.Flat;
            this.btnGuardar.Click+=new System.EventHandler(this.btnGuardar_Click);

            this.btnCancelar.Text="Cancelar"; this.btnCancelar.Location=new Point(220,385); this.btnCancelar.Size=new Size(100,35);
            this.btnCancelar.BackColor=Color.FromArgb(239,68,68); this.btnCancelar.ForeColor=Color.White; this.btnCancelar.FlatStyle=FlatStyle.Flat;
            this.btnCancelar.Click+=new System.EventHandler(this.btnCancelar_Click);

            this.Controls.AddRange(new Control[]{ lblTitulo, lblNombres,txtNombres, lblApellidos,txtApellidos, lblDocumento,txtDocumento, lblTelefono,txtTelefono, lblEmail,txtEmail, lblDireccion,txtDireccion, btnGuardar,btnCancelar });
            this.ResumeLayout(false);
        }

        private void SetLbl(Label l, string t, int y) { l.Text=t; l.ForeColor=Color.White; l.Location=new System.Drawing.Point(30,y+3); l.Size=new System.Drawing.Size(110,23); }
        private void SetTxt(TextBox t, int y) { t.Location=new System.Drawing.Point(150,y); t.Size=new System.Drawing.Size(280,23); }

        private Label lblTitulo,lblNombres,lblApellidos,lblDocumento,lblTelefono,lblEmail,lblDireccion;
        private TextBox txtNombres,txtApellidos,txtDocumento,txtTelefono,txtEmail,txtDireccion;
        private Button btnGuardar,btnCancelar;
    }
}
