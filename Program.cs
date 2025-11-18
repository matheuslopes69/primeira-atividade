using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace Projeto
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var conexao = new Conexao();
            var repositorio = new RepositorioAlunos(conexao);
            var menu = new Menu(repositorio);

            Console.WriteLine("Gerenciador de Alunos - C# + MySQL");
            menu.Mostrar();
        }
    }
}
