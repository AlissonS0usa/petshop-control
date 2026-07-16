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
using PetShop.DAO;

namespace PetShop
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
            //pictureBox1.Parent = pictureBox1;
            pictureBox1.BackColor = Color.Transparent;
            ContaCachorro();
            ContaPassaro();
            ContaGato();
        }

        private void Menu_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label19_Click(object sender, EventArgs e)
        {
            Produtos obj1 = new Produtos();
            obj1.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            funcionarios obj1 = new funcionarios();
            obj1.Show();
            this.Hide();
        }

        private void label17_Click(object sender, EventArgs e)
        {
            Cliente obj1 = new Cliente();
            obj1.Show();
            this.Hide();
        }

        private void label16_Click(object sender, EventArgs e)
        {
            Pagamento obj1 = new Pagamento();
            obj1.Show();
            this.Hide();
        }
        SqlConnection Con = new SqlConnection(Conexao.StringConexao);
        private void ContaCachorro()
        {
            string Cat = "Cachorro";
            Con.Open();
            SqlCommand cmd = new SqlCommand("Select SUM(ProdQty) from ProdutoTB where ProdCat = @ProdCat", Con);
            cmd.Parameters.AddWithValue("@ProdCat", Cat);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            lblCachorro.Text = dt.Rows[0][0].ToString();
            Con.Close();
        }
        private void ContaGato()
        {
            string Cat = "Gato";
            Con.Open();
            SqlCommand cmd = new SqlCommand("Select SUM(ProdQty) from ProdutoTB where ProdCat = @ProdCat", Con);
            cmd.Parameters.AddWithValue("@ProdCat", Cat);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            lblGatos.Text = dt.Rows[0][0].ToString();
            Con.Close();
        }
        private void ContaPassaro()
        {
            string Cat = "Pássaro";
            Con.Open();
            SqlCommand cmd = new SqlCommand("Select SUM(ProdQty) from ProdutoTB where ProdCat = @ProdCat", Con);
            cmd.Parameters.AddWithValue("@ProdCat", Cat);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            lblPassaro.Text = dt.Rows[0][0].ToString();
            Con.Close();
        }
        private void label15_Click(object sender, EventArgs e)
        {
            Form1 obj = new Form1();
            obj.Show();
            this.Hide();
        }

        private void lblCachorro_Click(object sender, EventArgs e)
        {

        }
    }
}
