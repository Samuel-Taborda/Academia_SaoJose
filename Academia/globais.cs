using System;
using System.Collections.Generic;
using System.Text;

namespace Academia
{
    internal class globais
    {
        public static bool logado = false;
        public static int nivel = 0;   // 0 = Básico - 1 = Gerente - 2 = Master
        public static string caminho = System.AppDomain.CurrentDomain.BaseDirectory.ToString();
        public static string nomeBanco = "bd_academia.db";
        public static string caminhoBanco = caminho + @"\Banco\";
        public static string caminhoFotos = caminho + @"\fotos\";
     
    }
}
