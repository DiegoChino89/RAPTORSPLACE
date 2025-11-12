using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace RAPTORSPLACE
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }
        BE.clsLogin login;
        BLL.logicaLogin glogin=new BLL.logicaLogin();
        private void log_ingresar_Click(object sender, EventArgs e)
        {
            bool username = new bool();
            bool password = new bool();
            login = new BE.clsLogin();
            login.Usuario= txbUsuario.Text;
            login.Contraseña=txbContraseña.Text;
            username = glogin.CompararUsuario(login);
            password = glogin.CompararContraseña(login);
            if (username == true && password == true)
            {
               Principal principal = new Principal();
                principal.Show();this.Hide();
            }
            else
            {
                MessageBox.Show("Error");
            }

            }

        private void btn_Salir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
