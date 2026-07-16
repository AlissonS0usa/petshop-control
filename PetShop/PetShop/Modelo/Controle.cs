using PetShop.DAO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetShop.Modelo
{
    public class Controle
    {
        public bool tem;
        public String menssagem = "";
        public bool acessar(String usuario, String senha)
        {
            LoginDaoComando login = new LoginDaoComando();
            tem = login.verificaLogin(usuario, senha);
            if(!login.menssagem.Equals(""))
            {
                this.menssagem = login.menssagem;
            }
            return tem;
        }
       
    }
}
