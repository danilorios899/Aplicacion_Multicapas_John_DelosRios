using System.Drawing;
using System.Windows.Forms;

namespace CapaPresentacion
{
    partial class FrmLogin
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
            this.lblUsuario   = new Label();
            this.lblPassword  = new Label();
            this.txtUsuario   = new TextBox();
            this.txtPassword  = new TextBox();
            this.btnIngresar  = new Button();
            this.btnCancelar  = new Button();
            this.SuspendLayout();

            // Formulario
            this.Text            = "Sistema de Gestión - Iniciar Sesión";
            this.Size            = new Size(400, 300);
            this.StartPosition   = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.BackColor       = Color.FromArgb(30, 30, 47);

            // lblTitulo
            this.lblTitulo.Text      = "INICIAR SESIÓN";
            this.lblTitulo.Font      = new Font("Segoe UI", 16, FontStyle.Bold);
            this.lblTitulo.ForeColor = Color.White;
            this.lblTitulo.Location  = new Point(90, 25);
            this.lblTitulo.Size      = new Size(220, 35);
            this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblUsuario
            this.lblUsuario.Text      = "Usuario:";
            this.lblUsuario.ForeColor = Color.White;
            this.lblUsuario.Location  = new Point(50, 85);
            this.lblUsuario.Size      = new Size(80, 23);

            // txtUsuario
            this.txtUsuario.Location = new Point(140, 82);
            this.txtUsuario.Size     = new Size(200, 23);

            // lblPassword
            this.lblPassword.Text      = "Contraseña:";
            this.lblPassword.ForeColor = Color.White;
            this.lblPassword.Location  = new Point(50, 125);
            this.lblPassword.Size      = new Size(80, 23);

            // txtPassword
            this.txtPassword.Location     = new Point(140, 122);
            this.txtPassword.Size         = new Size(200, 23);
            this.txtPassword.PasswordChar = '*';
            this.txtPassword.KeyPress    += new KeyPressEventHandler(this.txtPassword_KeyPress);

            // btnIngresar
            this.btnIngresar.Text      = "Ingresar";
            this.btnIngresar.Location  = new Point(100, 175);
            this.btnIngresar.Size      = new Size(90, 35);
            this.btnIngresar.BackColor = Color.FromArgb(99, 102, 241);
            this.btnIngresar.ForeColor = Color.White;
            this.btnIngresar.FlatStyle = FlatStyle.Flat;
            this.btnIngresar.Click    += new System.EventHandler(this.btnIngresar_Click);

            // btnCancelar
            this.btnCancelar.Text      = "Cancelar";
            this.btnCancelar.Location  = new Point(210, 175);
            this.btnCancelar.Size      = new Size(90, 35);
            this.btnCancelar.BackColor = Color.FromArgb(239, 68, 68);
            this.btnCancelar.ForeColor = Color.White;
            this.btnCancelar.FlatStyle = FlatStyle.Flat;
            this.btnCancelar.Click    += new System.EventHandler(this.btnCancelar_Click);

            this.Controls.AddRange(new Control[] {
                lblTitulo, lblUsuario, txtUsuario,
                lblPassword, txtPassword, btnIngresar, btnCancelar
            });

            this.ResumeLayout(false);
        }

        private Label   lblTitulo, lblUsuario, lblPassword;
        private TextBox txtUsuario, txtPassword;
        private Button  btnIngresar, btnCancelar;
    }
}
