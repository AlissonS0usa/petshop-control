using System;
using System.Data.SqlClient;
using System.IO;

namespace PetShop.DAO
{
    public class Conexao
    {
        SqlConnection Con = new SqlConnection();
        private static bool bancoPreparado = false;

        public static string StringConexao
        {
            get
            {
                return @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=" + LocalizarBanco() + @";Integrated Security=True;Connect Timeout=30";
            }
        }

        public Conexao()
        {
            Con.ConnectionString = StringConexao;
        }

        private static string LocalizarBanco()
        {
            DirectoryInfo diretorio = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);

            while (diretorio != null)
            {
                string caminhoBanco = Path.Combine(diretorio.FullName, "Banco de dados", "PetShopDb.mdf");
                if (File.Exists(caminhoBanco))
                {
                    return caminhoBanco;
                }

                diretorio = diretorio.Parent;
            }

            return Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\Banco de dados\PetShopDb.mdf"));
        }

        public SqlConnection conectar()
        {
            if (Con.State == System.Data.ConnectionState.Closed)
            {
                Con.Open();
            }
            PrepararBanco(Con);
            return Con;

        }

        public static void PrepararBanco(SqlConnection conexao)
        {
            if (bancoPreparado)
            {
                return;
            }

            try
            {
                using (SqlCommand cmd = new SqlCommand("ALTER TABLE FuncionarioTB ALTER COLUMN FunPass NVARCHAR(255) NOT NULL", conexao))
                {
                    cmd.ExecuteNonQuery();
                }

                bancoPreparado = true;
            }
            catch
            {
                bancoPreparado = true;
            }
        }
        public void desconectar()
        {
            if (Con.State == System.Data.ConnectionState.Open)
            {
                Con.Close();
            }
        }
    }
}
