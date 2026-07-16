//using PetShop.funcionarios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace PetShop
{
    public partial class Pagamento : Form
    {
        
        public Pagamento()
        {
            InitializeComponent();
            GetClientes();
            DisplayProduto();
            DisplayTransacao();


        }
        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\aliss\Documents\PetShopDb.mdf;Integrated Security=True;Connect Timeout=30");
        private void GetClientes()
        {
            Con.Open();
            SqlCommand cmd = new SqlCommand("Select ClieID from ClienteTB", Con);
            SqlDataReader Rdr;
            Rdr = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Columns.Add("ClieID", typeof(int));
            dt.Load(Rdr);
            cbClienteID.ValueMember = "ClieID";
            cbClienteID.DataSource = dt;
            Con.Close();

        }
        private void DisplayProduto()
        {
            Con.Open();
            string Query = "Select * from ProdutoTB";
            SqlDataAdapter sda = new SqlDataAdapter(Query, Con);
            SqlCommandBuilder Construtor = new SqlCommandBuilder(sda);
            var ds = new DataSet();
            sda.Fill(ds);
            dgvPagProdutos.DataSource = ds.Tables[0];
            Con.Close();
        }
        private void DisplayTransacao()
        {
            Con.Open();
            string Query = "Select * from PagamentoTB";
            SqlDataAdapter sda = new SqlDataAdapter(Query, Con);
            SqlCommandBuilder Construtor = new SqlCommandBuilder(sda);
            var ds = new DataSet();
            sda.Fill(ds);
            dgvTransacoes.DataSource = ds.Tables[0];
            Con.Close();
        }
        private void GetClieNome()
        {
            Con.Open();
            string Query = "Select * from ClienteTB where ClieID ='" + cbClienteID.SelectedValue.ToString() + "'";
            SqlCommand cmd = new SqlCommand(Query, Con);
            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            sda.Fill(dt);
            foreach (DataRow dr in dt.Rows)
            {
                txtPagNomeClie.Text = dr["ClieName"].ToString();
            }
            Con.Close();
        }
        private void UpdateStock()
        { 
            try
            {
                int novaQtd = stock - Convert.ToInt32(txtPagQtdProduto.Text);
                Con.Open();
                SqlCommand cmd = new SqlCommand("Update ProdutoTB set ProdQty=@PQ where ProdID=@PChave", Con);
                cmd.Parameters.AddWithValue("@PQ", novaQtd);
                cmd.Parameters.AddWithValue("@PChave", chave);
                cmd.ExecuteNonQuery();
                
                Con.Close();
                DisplayProduto();
                //Clear();
            }catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void Pagamento_Load(object sender, EventArgs e)
        {

        }
       

        int chave = 0;
        int stock = 0;
        private void Reiniciar()
        {
            txtPagNomeProduto.Text = "";
            txtPagQtdProduto.Text = "";
            txtPagPrecoProduto.Text = "";
            stock = 0;
            chave = 0;

        }

        private void btnPagReiniciar_Click(object sender, EventArgs e)
        {
            Reiniciar();
        }
       

        private void dgvPagProdutos_DoubleClick(object sender, EventArgs e)
        {
            
            txtPagNomeProduto.Text = dgvPagProdutos.CurrentRow.Cells[1].Value.ToString();
            stock = Convert.ToInt32(dgvPagProdutos.CurrentRow.Cells[3].Value.ToString());
            txtPagPrecoProduto.Text = dgvPagProdutos.CurrentRow.Cells[4].Value.ToString();
            if (txtPagNomeProduto.Text == "")
            {
                chave = 0;
            }
            else
            {
                chave = Convert.ToInt32(dgvPagProdutos.CurrentRow.Cells[0].Value.ToString());
            }
        }
        int n = 0, GrdTotal = 0;
        private void button3_Click(object sender, EventArgs e)
        {
            if(txtPagQtdProduto.Text == "" || Convert.ToInt32(txtPagQtdProduto.Text) > stock) 
            {
                MessageBox.Show("Não tem essa quantidade no estoque");
            }else if(txtPagQtdProduto.Text == "" || chave == 0)
            {
                MessageBox.Show("Faltando informação");
            }
            else
            {
                int total = Convert.ToInt32(txtPagQtdProduto.Text) * Convert.ToInt32(txtPagPrecoProduto.Text);
               
                DataGridViewRow newRow = new DataGridViewRow();
                bool columnsExist = false;
                foreach (DataGridViewColumn column in dgvFaturaProduto.Columns)
                {
                    if (column.Name == "Column1" || column.Name == "Column2" || column.Name == "Column3" ||
                        column.Name == "Column4" || column.Name == "Column5")
                    {
                        columnsExist = true;
                        break;
                    }
                }

                if (!columnsExist)
                {
                    dgvFaturaProduto.Columns.Add("Column1", "ID");
                    dgvFaturaProduto.Columns.Add("Column2", "Nome");
                    dgvFaturaProduto.Columns.Add("Column3", "Quantidade");
                    dgvFaturaProduto.Columns.Add("Column4", "Preço");
                    dgvFaturaProduto.Columns.Add("Column5", "Total");
                }
                newRow.CreateCells(dgvFaturaProduto);
                
                newRow.Cells[0].Value = (n + 1).ToString();  
                newRow.Cells[1].Value = txtPagNomeProduto.Text;
                newRow.Cells[2].Value = txtPagQtdProduto.Text;
                newRow.Cells[3].Value = txtPagPrecoProduto.Text;
                newRow.Cells[4].Value = total;
                GrdTotal = GrdTotal + total;
                dgvFaturaProduto.Rows.Add(newRow);
                n++;
                lblTotal.Text = "Rs" + GrdTotal;
                UpdateStock();
                Reiniciar();
                
            }
        }
        private void label19_Click(object sender, EventArgs e)
        {
            Produtos obj1 = new Produtos();
            obj1.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            var obj = new Cliente();
            obj.Show();
            this.Hide();
        }

        private void label18_Click(object sender, EventArgs e)
        {
            Menu obj = new Menu();
            obj.Show();
            this.Hide();
        }
        private void insertFatura()
        {
            try
            {
                Con.Open();
                SqlCommand cmd = new SqlCommand("insert into PagamentoTB (BDate,ClieID,ClieName,Amt) values(@BD,@CI,@CN,@Amt)", Con
                    );
                cmd.Parameters.AddWithValue("@BD", DateTime.Today.Date);
                cmd.Parameters.AddWithValue("@CI", cbClienteID.SelectedValue.ToString());
                cmd.Parameters.AddWithValue("@CN", txtPagNomeClie.Text);
                cmd.Parameters.AddWithValue("@Amt", GrdTotal);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Fatura salva!");
                Con.Close();
                DisplayTransacao();
                //Clear();
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.Message);
            }
        }
        string prodname;
        private void btnPagPrint_Click(object sender, EventArgs e)
        {
            insertFatura();
            printDocument1.DefaultPageSettings.PaperSize = new System.Drawing.Printing.PaperSize("pprnm", 285, 600);
            if(printPreviewDialog1.ShowDialog() == DialogResult.OK)
            {
                printDocument1.Print();
            }
            
        }
        int prodid, prodqty, prodprice, total1, pos = 60;

        private void btnPesquisarCliente_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM ProdutoTB WHERE ProdName LIKE '%" + txtPagNomeProduto.Text + "%'" +
               "ORDER BY ProdName";

            SqlConnection connection = Con;
            SqlCommand cmd = new SqlCommand(sql, connection);
            connection.Open();

            DataTable dt = new DataTable();
            SqlDataAdapter adapt = new SqlDataAdapter(cmd);
            adapt.Fill(dt);
            dgvPagProdutos.DataSource = dt;
            connection.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            funcionarios obj = new funcionarios();
            obj.Show();
            this.Hide();
        }

        private void cbClienteID_SelectionChangeCommitted(object sender, EventArgs e)
        {
            GetClieNome();
        }

        private void dgvFaturaProduto_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            e.Graphics.DrawString("PetShop Control", new Font("Century Gothic", 12, FontStyle.Bold), Brushes.Red, new Point(80));
            e.Graphics.DrawString("ID|PRODUTO|QTD   |PREÇO   |TOTAL", new Font("Century Gothic", 10, FontStyle.Bold), Brushes.Red, new Point(26, 40));
            foreach(DataGridViewRow row in dgvFaturaProduto.Rows)
            {
                prodid = Convert.ToInt32(row.Cells["Column1"].Value);
                prodname = "" + row.Cells["Column2"].Value;
                prodprice = Convert.ToInt32(row.Cells["Column3"].Value);
                prodqty = Convert.ToInt32(row.Cells["Column4"].Value);
                total1 = Convert.ToInt32(row.Cells["Column5"].Value);
                e.Graphics.DrawString("" + prodid, new Font("Century Gothic", 8, FontStyle.Bold), Brushes.Blue, new Point(26, pos));
                e.Graphics.DrawString("" + prodname, new Font("Century Gothic", 8, FontStyle.Bold), Brushes.Blue, new Point(45, pos));
                e.Graphics.DrawString("" + prodprice, new Font("Century Gothic", 8, FontStyle.Bold), Brushes.Blue, new Point(120, pos));
                e.Graphics.DrawString("" + prodqty, new Font("Century Gothic", 8, FontStyle.Bold), Brushes.Blue, new Point(170, pos));
                e.Graphics.DrawString("" + total1, new Font("Century Gothic", 8, FontStyle.Bold), Brushes.Blue, new Point(235, pos));
                pos = pos + 20;
            }
            e.Graphics.DrawString("Geral total: Rs" + GrdTotal, new Font("Century Gothic", 12, FontStyle.Bold), Brushes.Crimson, new Point(50, pos + 50));
            e.Graphics.DrawString("*************PetShop*************", new Font("Century Gothic", 12, FontStyle.Bold), Brushes.Red, new Point(10, pos + 85));
            dgvFaturaProduto.Rows.Clear();
            dgvFaturaProduto.Refresh();
            pos = 100;
            GrdTotal = 0;
            n = 0;
        }

        private void label15_Click(object sender, EventArgs e)
        {
            Form1 obj = new Form1();
            obj.Show();
            this.Hide();
        }
    }
}
