using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace App3A.Login
{
    public partial class frmLogin : Form
    {
        private int contador = 0;
        private frmPrincipal principal;

        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUser.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (user == "Luis" && password == "Mendoza" )
            {
                this.Hide();
                principal = new frmPrincipal();
                principal.Show();
            }
            else
            {
                if (contador < 2)
                {
                    lblError.Text = "Credenciales incorrectas. " + (contador + 1) + " intentos.";
                    lblError.Visible = true;
                    txtUser.Clear();
                    txtPassword.Clear();
                    contador++;
                }
                else
                {
                    this.Close();
                }
            }

        }

        private void txtUser_Enter(object sender, EventArgs e)
        {
            lblError.Visible = false;
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
