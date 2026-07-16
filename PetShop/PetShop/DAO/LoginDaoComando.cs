using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PetShop.DAO
{
    class LoginDaoComando
    {
        
        public bool tem = false;
        public String menssagem = "";
        SqlCommand cmd = new SqlCommand();
        Conexao conx = new Conexao();
        SqlDataReader dr;
        public bool verificaLogin(String usuario, String senha)
        {
            cmd.CommandText = "select * from FuncionarioTB where FunName = @usuario and FunPass = @senha";
            cmd.Parameters.AddWithValue("@usuario", usuario);
            cmd.Parameters.AddWithValue("@senha", senha);
            

            try
            {
                cmd.Connection = conx.conectar();
                dr = cmd.ExecuteReader();
                if(dr.HasRows)
                {
                    tem= true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return tem;
        }
    }
}
