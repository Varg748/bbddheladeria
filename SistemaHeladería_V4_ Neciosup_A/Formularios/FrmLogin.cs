using System;
using System.Windows.Forms;
using SistemaHeladería_V4__Neciosup_A.Classes; 

namespace SistemaHeladería_V4__Neciosup_A.Formularios
{
    public partial class FrmLogin : Form
    {
        private ClsUsuario usuarioNegocio = new ClsUsuario();

        public FrmLogin()
        {
            InitializeComponent();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsuario.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Por favor, ingrese su usuario y contraseña.", "Campos Vacíos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string user = txtUsuario.Text.Trim();
            string pass = txtPassword.Text.Trim();

            if (usuarioNegocio.IniciarSesion(user, pass))
            {
                MessageBox.Show("¡Bienvenido al Sistema de Heladería!", "Acceso Concedido", MessageBoxButtons.OK, MessageBoxIcon.Information);

                MDIPrincipal mdi = new MDIPrincipal();
                mdi.Show();
                this.Hide();
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}