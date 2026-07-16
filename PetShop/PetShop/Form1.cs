using PetShop.Modelo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PetShop
{
    public partial class Form1 : Form
    {
        internal static string funcionarios;

        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            Controle controle = new Controle();
            controle.acessar(txtUsuario.Text,txtSenha.Text);
            if (controle.tem)
            {
                MessageBox.Show("Logado com sucesso!");
                Menu obj = new Menu();
                obj.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Login ou senha incorretos!");
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            funcionarios obj1 = new funcionarios();
            obj1.Show();
            this.Hide();
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            CadastrarUsuario obj   = new CadastrarUsuario();
            obj.Show();
            this.Hide();
        }
    }
}
