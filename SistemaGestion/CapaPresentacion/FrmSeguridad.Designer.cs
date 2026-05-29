using System.Drawing;
using System.Windows.Forms;

namespace CapaPresentacion
{
    partial class FrmSeguridad
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitulo         = new Label();
            this.lblUsuario        = new Label();
            this.lblNuevoPassword  = new Label();
            this.lblConfirmar      = new Label();
            this.txtUsuario        = new TextBox();
            this.txtNuevoPassword  = new TextBox();
            this.txtConfirmar      = new TextBox();
            this.btnGuardar        = new Button();
            this.btnCancelar       = new Button();
            this.SuspendLayout();

            this.Text            = "Seguridad - Cambiar Contraseña";
            this.Size            = new Size(420, 320);
            this.StartPosition   = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.BackColor       = Color.FromArgb(30, 30, 47);
            this.Load           += new System.EventHandler(this.FrmSeguridad_Load);

            this.lblTitulo.Text      = "CAMBIAR CONTRASEÑA";
            this.lblTitulo.Font      = new Font("Segoe UI", 13, FontStyle.Bold);
            this.lblTitulo.ForeColor = Color.White;
            this.lblTitulo.Location  = new Point(70, 20);
            this.lblTitulo.Size      = new Size(280, 30);
            this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            SetLabel(lblUsuario,       "Usuario:",           55);
            SetLabel(lblNuevoPassword, "Nueva contraseña:",  100);
            SetLabel(lblConfirmar,     "Confirmar:",         145);

            SetTextBox(txtUsuario,       55);
            SetTextBox(txtNuevoPassword, 100); txtNuevoPassword.PasswordChar = '*';
            SetTextBox(txtConfirmar,     145); txtConfirmar.PasswordChar = '*';

            this.btnGuardar.Text      = "Guardar";
            this.btnGuardar.Location  = new Point(100, 200);
            this.btnGuardar.Size      = new Size(90, 35);
            this.btnGuardar.BackColor = Color.FromArgb(99, 102, 241);
            this.btnGuardar.ForeColor = Color.White;
            this.btnGuardar.FlatStyle = FlatStyle.Flat;
            this.btnGuardar.Click    += new System.EventHandler(this.btnGuardar_Click);

            this.btnCancelar.Text      = "Cancelar";
            this.btnCancelar.Location  = new Point(210, 200);
            this.btnCancelar.Size      = new Size(90, 35);
            this.btnCancelar.BackColor = Color.FromArgb(239, 68, 68);
            this.btnCancelar.ForeColor = Color.White;
            this.btnCancelar.FlatStyle = FlatStyle.Flat;
            this.btnCancelar.Click    += new System.EventHandler(this.btnCancelar_Click);

            this.Controls.AddRange(new Control[] {
                lblTitulo, lblUsuario, txtUsuario,
                lblNuevoPassword, txtNuevoPassword,
                lblConfirmar, txtConfirmar,
                btnGuardar, btnCancelar
            });
            this.ResumeLayout(false);
        }

        private void SetLabel(Label lbl, string text, int y)
        {
            lbl.Text      = text;
            lbl.ForeColor = Color.White;
            lbl.Location  = new Point(30, y);
            lbl.Size      = new Size(130, 23);
        }

        private void SetTextBox(TextBox txt, int y)
        {
            txt.Location = new Point(170, y);
            txt.Size     = new Size(200, 23);
        }

        private Label   lblTitulo, lblUsuario, lblNuevoPassword, lblConfirmar;
        private TextBox txtUsuario, txtNuevoPassword, txtConfirmar;
        private Button  btnGuardar, btnCancelar;
    }
}
