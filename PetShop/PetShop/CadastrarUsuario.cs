using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PetShop
{
    public partial class CadastrarUsuario : Form
    {
        public CadastrarUsuario()
        {
            InitializeComponent();
        }
        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\aliss\Documents\PetShopDb.mdf;Integrated Security=True;Connect Timeout=30");

        private void CadastrarUsuario_Load(object sender, EventArgs e)
        {

        }
        private void Clear()
        {
            txtNomeCad.Text = "";
            txtEnderecoCad.Text = "";
            txtTelefoneCad.Text = "";
            txtSenhaCad.Text = "";
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            if (txtNomeCad.Text == "" || txtEnderecoCad.Text == "" || txtTelefoneCad.Text == "" || txtSenhaCad.Text == "")
            {
                MessageBox.Show("Faltando informacao");
            }
            else
            {
                try
                {
                    Con.Open();
                    SqlCommand cmd = new SqlCommand("insert into FuncionarioTB (FunName,FunAdd,FunDOB,FunPhone,FunPass) values(@FN,@FA,@FD,@FP,@FPa)", Con
                        );
                    cmd.Parameters.AddWithValue("@FN", txtNomeCad.Text);
                    cmd.Parameters.AddWithValue("@FA", txtEnderecoCad.Text);
                    cmd.Parameters.AddWithValue("@FD", dateNascCad.Value.Date);
                    cmd.Parameters.AddWithValue("@FP", txtTelefoneCad.Text);
                    cmd.Parameters.AddWithValue("@FPa", txtSenhaCad.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Funcionario adicionado");
                    Con.Close();
                    
                    Clear();
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();   
            form.Show();
            this.Hide();
        }
    }
}
