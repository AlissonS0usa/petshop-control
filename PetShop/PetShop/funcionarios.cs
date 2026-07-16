using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Windows.Forms.VisualStyles;
using PetShop.DAO;

namespace PetShop
{
    public partial class funcionarios : Form
    {
        //funcionarios fun = new funcionarios();
        
        public funcionarios()
        {
            InitializeComponent();
            DisplayFuncionario();
        }
        SqlConnection Con = new SqlConnection(Conexao.StringConexao);
        int chave;
        private void DisplayFuncionario()
        {
            Con.Open();
            string Query = "Select * from FuncionarioTB";  
            SqlDataAdapter sda = new SqlDataAdapter(Query, Con);
            SqlCommandBuilder Construtor = new SqlCommandBuilder(sda);
            var ds = new DataSet();
            sda.Fill(ds);
            dgvFuncionario.DataSource = ds.Tables[0];
            if (dgvFuncionario.Columns.Count > 5)
            {
                dgvFuncionario.Columns[5].Visible = false;
            }


            Con.Close();
        }
        private void Clear()
        {
            txtNomeFun.Text = "";
            txtEnderecoFun.Text = "";
            txtTelefoneFun.Text = "";
            txtSenhaFun.Text = "";
        }
        
        private void btnSalvarFun_Click(object sender, EventArgs e)
        {
            if(txtNomeFun.Text == "" || txtEnderecoFun.Text == "" || txtTelefoneFun.Text == "" || txtSenhaFun.Text== "")
            {
                MessageBox.Show("Preencha todos os campos obrigatorios.");
            }
            else
            {
                try
                {
                    Con.Open();
                    Conexao.PrepararBanco(Con);
                    SqlCommand cmd = new SqlCommand("insert into FuncionarioTB (FunName,FunAdd,FunDOB,FunPhone,FunPass) values(@FN,@FA,@FD,@FP,@FPa)", Con 
                        );
                    cmd.Parameters.AddWithValue("@FN", txtNomeFun.Text);
                    cmd.Parameters.AddWithValue("@FA", txtEnderecoFun.Text);
                    cmd.Parameters.AddWithValue("@FD", dateNascFun.Value.Date);
                    cmd.Parameters.AddWithValue("@FP", txtTelefoneFun.Text);
                    cmd.Parameters.AddWithValue("@FPa", SenhaHelper.GerarHash(txtSenhaFun.Text));
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Funcionario adicionado com sucesso.");
                    Con.Close();
                    DisplayFuncionario();
                    Clear();
                }catch(Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void btnEditarFun_Click(object sender, EventArgs e)
        {
            if (txtNomeFun.Text == "" || txtEnderecoFun.Text == "" || txtTelefoneFun.Text == "")
            {
                MessageBox.Show("Preencha todos os campos obrigatorios.");
            }
            else
            {
                try
                {
                    Con.Open();
                    Conexao.PrepararBanco(Con);
                    SqlCommand cmd;
                    if (txtSenhaFun.Text == "")
                    {
                        cmd = new SqlCommand("Update FuncionarioTB set FunName=@FN,FunAdd=@FA,FunDOB=@FD,FunPhone=@FP where FunNum=@FChave", Con);
                    }
                    else
                    {
                        cmd = new SqlCommand("Update FuncionarioTB set FunName=@FN,FunAdd=@FA,FunDOB=@FD,FunPhone=@FP,FunPass=@FPa where FunNum=@FChave", Con);
                        cmd.Parameters.AddWithValue("@FPa", SenhaHelper.GerarHash(txtSenhaFun.Text));
                    }

                    cmd.Parameters.AddWithValue("@FN", txtNomeFun.Text);
                    cmd.Parameters.AddWithValue("@FA", txtEnderecoFun.Text);
                    cmd.Parameters.AddWithValue("@FD", dateNascFun.Value.Date);
                    cmd.Parameters.AddWithValue("@FP", txtTelefoneFun.Text);
                    cmd.Parameters.AddWithValue("@FChave", chave);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Funcionario editado com sucesso.");
                    Con.Close();
                    DisplayFuncionario();
                    Clear();
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void dgvFuncionario_DoubleClick(object sender, EventArgs e)
        {
            chave = Convert.ToInt32(dgvFuncionario.CurrentRow.Cells[0].Value.ToString());
            txtNomeFun.Text = dgvFuncionario.CurrentRow.Cells[1].Value.ToString();
            txtEnderecoFun.Text = dgvFuncionario.CurrentRow.Cells[2].Value.ToString();
            dateNascFun.Value = Convert.ToDateTime(dgvFuncionario.CurrentRow.Cells[3].Value);
            txtTelefoneFun.Text = dgvFuncionario.CurrentRow.Cells[4].Value.ToString();
            txtSenhaFun.Text = "";
        }

        private void btnRemoverFun_Click(object sender, EventArgs e)
        {
            chave = Convert.ToInt32(dgvFuncionario.CurrentRow.Cells[0].Value.ToString());
            if (MessageBox.Show("Deseja excluir o registro?", "Confirma Exclusão", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    Con.Open();
                    SqlCommand cmd = new SqlCommand("delete from FuncionarioTB where FunNum = @FunChave", Con
                        );
                    cmd.Parameters.AddWithValue("@FunChave", chave);
                  
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Funcionario removido com sucesso.");
                    Con.Close();
                    DisplayFuncionario();
                    Clear();
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void label16_Click(object sender, EventArgs e)
        {
           Pagamento obj = new Pagamento();
            obj.Show();
            this.Hide();
        }

        private void label18_Click(object sender, EventArgs e)
        {
            Menu obj = new Menu();
            obj.Show();
            this.Hide();
        }

        private void label15_Click(object sender, EventArgs e)
        {
            Form1 obj = new Form1();
            obj.Show();
            this.Hide();
        }

        private void funcionarios_Load(object sender, EventArgs e)
        {

        }

        private void txtNomeFun_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgvFuncionario_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnPesquisarCliente_Click(object sender, EventArgs e)
        {
            
        }

        private void btnPesquisarCliente_Click_1(object sender, EventArgs e)
        {
            
        }
    }
}
