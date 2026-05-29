using System.Drawing;
using System.Windows.Forms;

namespace CapaPresentacion
{
    partial class FrmEmpleados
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
            this.lblNombres   = new Label();
            this.lblApellidos = new Label();
            this.lblDocumento = new Label();
            this.lblTelefono  = new Label();
            this.lblEmail     = new Label();
            this.lblCargo     = new Label();
            this.txtNombres   = new TextBox();
            this.txtApellidos = new TextBox();
            this.txtDocumento = new TextBox();
            this.txtTelefono  = new TextBox();
            this.txtEmail     = new TextBox();
            this.txtCargo     = new TextBox();
            this.btnGuardar   = new Button();
            this.btnCancelar  = new Button();
            this.SuspendLayout();

            this.Text            = "Empleado";
            this.Size            = new Size(480, 430);
            this.StartPosition   = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.BackColor       = Color.FromArgb(30, 30, 47);
            this.Load           += new System.EventHandler(this.FrmEmpleados_Load);

            this.lblTitulo.Text      = "DATOS DEL EMPLEADO";
            this.lblTitulo.Font      = new Font("Segoe UI", 13, FontStyle.Bold);
            this.lblTitulo.ForeColor = Color.White;
            this.lblTitulo.Location  = new Point(120, 15);
            this.lblTitulo.Size      = new Size(250, 28);

            int startY = 60;
            SetLabel(lblNombres,   "Nombres:",    startY);
            SetLabel(lblApellidos, "Apellidos:",  startY + 45);
            SetLabel(lblDocumento, "Documento:",  startY + 90);
            SetLabel(lblTelefono,  "Teléfono:",   startY + 135);
            SetLabel(lblEmail,     "Email:",      startY + 180);
            SetLabel(lblCargo,     "Cargo:",      startY + 225);

            SetTextBox(txtNombres,   startY);
            SetTextBox(txtApellidos, startY + 45);
            SetTextBox(txtDocumento, startY + 90);
            SetTextBox(txtTelefono,  startY + 135);
            SetTextBox(txtEmail,     startY + 180);
            SetTextBox(txtCargo,     startY + 225);

            this.btnGuardar.Text      = "Guardar";
            this.btnGuardar.Location  = new Point(110, 355);
            this.btnGuardar.Size      = new Size(100, 35);
            this.btnGuardar.BackColor = Color.FromArgb(99, 102, 241);
            this.btnGuardar.ForeColor = Color.White;
            this.btnGuardar.FlatStyle = FlatStyle.Flat;
            this.btnGuardar.Click    += new System.EventHandler(this.btnGuardar_Click);

            this.btnCancelar.Text      = "Cancelar";
            this.btnCancelar.Location  = new Point(230, 355);
            this.btnCancelar.Size      = new Size(100, 35);
            this.btnCancelar.BackColor = Color.FromArgb(239, 68, 68);
            this.btnCancelar.ForeColor = Color.White;
            this.btnCancelar.FlatStyle = FlatStyle.Flat;
            this.btnCancelar.Click    += new System.EventHandler(this.btnCancelar_Click);

            this.Controls.AddRange(new Control[] {
                lblTitulo,
                lblNombres, txtNombres, lblApellidos, txtApellidos,
                lblDocumento, txtDocumento, lblTelefono, txtTelefono,
                lblEmail, txtEmail, lblCargo, txtCargo,
                btnGuardar, btnCancelar
            });
            this.ResumeLayout(false);
        }

        private void SetLabel(Label lbl, string text, int y)
        {
            lbl.Text      = text;
            lbl.ForeColor = Color.White;
            lbl.Location  = new System.Drawing.Point(30, y + 3);
            lbl.Size      = new System.Drawing.Size(110, 23);
        }

        private void SetTextBox(TextBox txt, int y)
        {
            txt.Location = new System.Drawing.Point(150, y);
            txt.Size     = new System.Drawing.Size(280, 23);
        }

        private Label   lblTitulo, lblNombres, lblApellidos, lblDocumento, lblTelefono, lblEmail, lblCargo;
        private TextBox txtNombres, txtApellidos, txtDocumento, txtTelefono, txtEmail, txtCargo;
        private Button  btnGuardar, btnCancelar;
    }
}
