using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace PetShop.DAO
{
    class LoginDaoComando
    {
        public bool tem = false;
        public String menssagem = "";
        Conexao conx = new Conexao();

        public bool verificaLogin(String usuario, String senha)
        {
            try
            {
                SqlConnection conexao = conx.conectar();
                int funcionarioId = 0;
                string senhaBanco = "";

                using (SqlCommand cmd = new SqlCommand("select FunNum, FunPass from FuncionarioTB where FunName = @usuario", conexao))
                {
                    cmd.Parameters.AddWithValue("@usuario", usuario);

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            funcionarioId = Convert.ToInt32(dr["FunNum"]);
                            senhaBanco = dr["FunPass"].ToString();
                        }
                    }
                }

                if (funcionarioId > 0 && SenhaHelper.Verificar(senha, senhaBanco))
                {
                    tem = true;

                    if (!SenhaHelper.EstaComHash(senhaBanco))
                    {
                        AtualizarSenhaParaHash(conexao, funcionarioId, senha);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conx.desconectar();
            }

            return tem;
        }

        private void AtualizarSenhaParaHash(SqlConnection conexao, int funcionarioId, string senha)
        {
            using (SqlCommand cmd = new SqlCommand("update FuncionarioTB set FunPass = @senha where FunNum = @id", conexao))
            {
                cmd.Parameters.AddWithValue("@senha", SenhaHelper.GerarHash(senha));
                cmd.Parameters.AddWithValue("@id", funcionarioId);
                cmd.ExecuteNonQuery();
            }
        }
    }
}

