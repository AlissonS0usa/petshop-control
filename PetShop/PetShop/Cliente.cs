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
    public partial class Cliente : Form
    {
        public Cliente()
        {
            InitializeComponent();
            DisplayCliente();
        }
        int chave;
        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\aliss\Documents\PetShopDb.mdf;Integrated Security=True;Connect Timeout=30");
        private void DisplayCliente()
        {
            Con.Open();
            string Query = "Select * from ClienteTB";
            SqlDataAdapter sda = new SqlDataAdapter(Query, Con);
            SqlCommandBuilder Construtor = new SqlCommandBuilder(sda);
            var ds = new DataSet();
            sda.Fill(ds);
            dgvCliente.DataSource = ds.Tables[0];


            Con.Close();
        }
        private void Clear()
        {
            txtNomeClie.Text = "";
            txtEnderecoClie.Text = "";
            txtTelefoneClie.Text = "";
        }
        private void Cliente_Load(object sender, EventArgs e)
        {

        }

        private void btnSalvarClie_Click(object sender, EventArgs e)
        {
            if (txtNomeClie.Text == "" || txtEnderecoClie.Text == "" || txtTelefoneClie.Text == "")
            {
                MessageBox.Show("Faltando informacao");
            }
            else
            {
                try
                {
                    Con.Open();
                    SqlCommand cmd = new SqlCommand("insert into ClienteTB (ClieName,ClieAdd,CliePhone) values(@CN,@CA,@CP)", Con
                        );
                    cmd.Parameters.AddWithValue("@CN", txtNomeClie.Text);
                    cmd.Parameters.AddWithValue("@CA", txtEnderecoClie.Text);
                    cmd.Parameters.AddWithValue("@CP", txtTelefoneClie.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Cliente adicionado");
                    Con.Close();
                    DisplayCliente();
                    Clear();
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void btnRemoverClie_Click(object sender, EventArgs e)
        {
            chave = Convert.ToInt32(dgvCliente.CurrentRow.Cells[0].Value.ToString());
            if (MessageBox.Show("Deseja excluir o registro?", "Confirma Exclusão", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    Con.Open();
                    SqlCommand cmd = new SqlCommand("delete from ClienteTB where ClieID = @ClieChave", Con
                        );
                    cmd.Parameters.AddWithValue("@ClieChave", chave);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Cliente Removido");
                    Con.Close();
                    DisplayCliente();
                    Clear();
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void txtNomeClie_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnEditarClie_Click(object sender, EventArgs e)
        {
            if (txtNomeClie.Text == "" || txtEnderecoClie.Text == "" || txtTelefoneClie.Text == "")
            {
                MessageBox.Show("Faltando informacao");
            }
            else
            {
                try
                {
                    Con.Open();
                    SqlCommand cmd = new SqlCommand("Update ClienteTB set ClieName=@CN,ClieAdd=@CA,CliePhone=@CP where ClieID=@CChave", Con
                        );
                    cmd.Parameters.AddWithValue("@CN", txtNomeClie.Text);
                    cmd.Parameters.AddWithValue("@CA", txtEnderecoClie.Text);
                    cmd.Parameters.AddWithValue("@CP", txtTelefoneClie.Text);
                    cmd.Parameters.AddWithValue("@CChave", chave);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Funcionario Editado!!");
                    Con.Close();
                    DisplayCliente();
                    Clear();
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void dgvCliente_DoubleClick(object sender, EventArgs e)
        {
            chave = Convert.ToInt32(dgvCliente.CurrentRow.Cells[0].Value.ToString());
            txtNomeClie.Text = dgvCliente.CurrentRow.Cells[1].Value.ToString();
            txtEnderecoClie.Text = dgvCliente.CurrentRow.Cells[2].Value.ToString();
            txtTelefoneClie.Text = dgvCliente.CurrentRow.Cells[3].Value.ToString();
        }

        private void label18_Click(object sender, EventArgs e)
        {
            Menu obj = new Menu();
            obj.Show();
            this.Hide();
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
