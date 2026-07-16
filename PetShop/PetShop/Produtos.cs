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
    public partial class Produtos : Form
    {
        public Produtos()
        {
            InitializeComponent();
            DisplayProduto();
        }
        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\aliss\Documents\PetShopDb.mdf;Integrated Security=True;Connect Timeout=30");
        int chave;
        private void DisplayProduto()
        {
            Con.Open();
            string Query = "Select * from ProdutoTB";
            SqlDataAdapter sda = new SqlDataAdapter(Query, Con);
            SqlCommandBuilder Construtor = new SqlCommandBuilder(sda);
            var ds = new DataSet();
            sda.Fill(ds);
            dgvProduto.DataSource = ds.Tables[0];


            Con.Close();
        }
        private void Clear()
        {
            txtNomeProd.Text = "";
            txtQtdProd.Text = "";
            txtPrecoProd.Text = "";
            cbCategoriaProd.SelectedIndex = 0;
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {
            
        }

        private void btnSalvarFun_Click(object sender, EventArgs e)
        {
            if (txtNomeProd.Text == "" || cbCategoriaProd.SelectedIndex == -1 || txtQtdProd.Text == "" || txtPrecoProd.Text == "")
            {
                MessageBox.Show("Faltando informacao");
            }
            else
            {
                try
                {
                    Con.Open();
                    SqlCommand cmd = new SqlCommand("insert into ProdutoTB (ProdName,ProdCat,ProdQty,ProdPrice) values(@PN,@PC,@PQ,@PP)", Con
                        );
                    cmd.Parameters.AddWithValue("@PN", txtNomeProd.Text);
                    cmd.Parameters.AddWithValue("@PC", cbCategoriaProd.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@PQ", txtQtdProd.Text);
                    cmd.Parameters.AddWithValue("@PP", txtPrecoProd.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Produto adicionado");
                    Con.Close();
                    DisplayProduto();
                    Clear();
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void btnEditarFun_Click(object sender, EventArgs e)
        {
            if (txtNomeProd.Text == "" || cbCategoriaProd.SelectedIndex == -1 || txtQtdProd.Text == "" || txtPrecoProd.Text == "")
            {
                MessageBox.Show("Faltando informacao");
            }
            else
            {
                try
                {
                    Con.Open();
                    SqlCommand cmd = new SqlCommand("Update ProdutoTB set ProdName=@PN,ProdCat=@PC,ProdQty=@PQ,ProdPrice=@PP where ProdID=@PChave", Con
                        );
                    cmd.Parameters.AddWithValue("@PN", txtNomeProd.Text);
                    cmd.Parameters.AddWithValue("@PC", cbCategoriaProd.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@PQ", txtQtdProd.Text);
                    cmd.Parameters.AddWithValue("@PP", txtPrecoProd.Text);
                    cmd.Parameters.AddWithValue("@PChave", chave);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Produto Editado!!");
                    Con.Close();
                    DisplayProduto();
                    Clear();
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void dgvProduto_DoubleClick(object sender, EventArgs e)
        {
            chave = Convert.ToInt32(dgvProduto.CurrentRow.Cells[0].Value.ToString());
            txtNomeProd.Text = dgvProduto.CurrentRow.Cells[1].Value.ToString();
            cbCategoriaProd.Text = dgvProduto.CurrentRow.Cells[2].Value.ToString();
            txtQtdProd.Text = dgvProduto.CurrentRow.Cells[3].Value.ToString();
            txtPrecoProd.Text = dgvProduto.CurrentRow.Cells[4].Value.ToString();
        }

        private void btnRemoverFun_Click(object sender, EventArgs e)
        {
            chave = Convert.ToInt32(dgvProduto.CurrentRow.Cells[0].Value.ToString());
            if (MessageBox.Show("Deseja excluir o registro?", "Confirma Exclusão", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    Con.Open();
                    SqlCommand cmd = new SqlCommand("delete from ProdutoTB where ProdID = @ProdChave", Con
                        );
                    cmd.Parameters.AddWithValue("@ProdChave", chave);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Produto Removido!");
                    Con.Close();
                    DisplayProduto();
                    Clear();
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void label18_Click(object sender, EventArgs e)
        {
            Menu obj = new Menu();
            obj.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            funcionarios obj1 = new funcionarios();
            obj1.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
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

        private void label15_Click(object sender, EventArgs e)
        {
            Form1 obj = new Form1();
            obj.Show();
            this.Hide();
        }
    }
    
}
