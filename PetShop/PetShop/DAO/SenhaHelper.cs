using System;
using System.Security.Cryptography;

namespace PetShop.DAO
{
    public static class SenhaHelper
    {
        private const int Iteracoes = 100000;
        private const int TamanhoSalt = 16;
        private const int TamanhoHash = 32;
        private const string Prefixo = "PBKDF2";

        public static string GerarHash(string senha)
        {
            byte[] salt = new byte[TamanhoSalt];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            byte[] hash = GerarPbkdf2(senha, salt, Iteracoes);

            return Prefixo + "$" + Iteracoes + "$" + Convert.ToBase64String(salt) + "$" + Convert.ToBase64String(hash);
        }

        public static bool Verificar(string senha, string senhaBanco)
        {
            if (string.IsNullOrEmpty(senhaBanco))
            {
                return false;
            }

            if (!EstaComHash(senhaBanco))
            {
                return senhaBanco == senha;
            }

            string[] partes = senhaBanco.Split('$');
            if (partes.Length != 4)
            {
                return false;
            }

            int iteracoes;
            if (!int.TryParse(partes[1], out iteracoes))
            {
                return false;
            }

            byte[] salt = Convert.FromBase64String(partes[2]);
            byte[] hashBanco = Convert.FromBase64String(partes[3]);
            byte[] hashInformado = GerarPbkdf2(senha, salt, iteracoes);

            return CompararBytes(hashBanco, hashInformado);
        }

        public static bool EstaComHash(string senhaBanco)
        {
            return !string.IsNullOrEmpty(senhaBanco) && senhaBanco.StartsWith(Prefixo + "$");
        }

        private static byte[] GerarPbkdf2(string senha, byte[] salt, int iteracoes)
        {
            using (var pbkdf2 = new Rfc2898DeriveBytes(senha, salt, iteracoes))
            {
                return pbkdf2.GetBytes(TamanhoHash);
            }
        }

        private static bool CompararBytes(byte[] primeiro, byte[] segundo)
        {
            if (primeiro.Length != segundo.Length)
            {
                return false;
            }

            int diferenca = 0;
            for (int i = 0; i < primeiro.Length; i++)
            {
                diferenca |= primeiro[i] ^ segundo[i];
            }

            return diferenca == 0;
        }
    }
}

