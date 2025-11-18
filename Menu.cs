using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Projeto
{
    
        public class Menu
        {
            private readonly RepositorioAlunos repositorio;

            public Menu(RepositorioAlunos repo)
            {
                repositorio = repo;
            }

            public void Mostrar()
            {
                int opcao;

                do
                {
                    Console.Clear();
                    Console.WriteLine("=== SISTEMA DE GESTÃO DE ALUNOS ===");
                    Console.WriteLine("1 - Listar alunos");
                    Console.WriteLine("2 - Adicionar aluno");
                    Console.WriteLine("3 - Atualizar aluno");
                    Console.WriteLine("4 - Remover aluno");
                    Console.WriteLine("0 - Sair");
                    Console.Write("Escolha: ");

                    int.TryParse(Console.ReadLine(), out opcao);

                    Console.Clear();

                    switch (opcao)
                    {
                        case 1:
                            repositorio.Listar();
                            break;

                        case 2:
                            Adicionar();
                            break;

                        case 3:
                            Atualizar();
                            break;

                        case 4:
                            Remover();
                            break;

                        case 0:
                            Console.WriteLine("Saindo...");
                            break;

                        default:
                            Console.WriteLine("Opção inválida!");
                            break;
                    }

                    if (opcao != 0)
                    {
                        Console.WriteLine("\nPressione ENTER para continuar...");
                        Console.ReadLine();
                    }

                } while (opcao != 0);
            }

            private void Adicionar()
            {
                Console.WriteLine("=== NOVO ALUNO ===");
                Console.Write("Nome: ");
                string nome = Console.ReadLine();

                Console.Write("Idade: ");
                int idade = int.Parse(Console.ReadLine());

                Console.Write("Curso: ");
                string curso = Console.ReadLine();

                repositorio.Inserir(new Aluno(nome, idade, curso));
            }

            private void Atualizar()
            {
                Console.WriteLine("=== ATUALIZAR ALUNO ===");
                Console.Write("ID do aluno: ");
                int id = int.Parse(Console.ReadLine());

                Console.Write("Novo nome: ");
                string nome = Console.ReadLine();

                Console.Write("Nova idade: ");
                int idade = int.Parse(Console.ReadLine());

                Console.Write("Novo curso: ");
                string curso = Console.ReadLine();

                repositorio.Atualizar(new Aluno(id, nome, idade, curso));
            }

            private void Remover()
            {
                Console.WriteLine("=== REMOVER ALUNO ===");
                Console.Write("ID: ");
                int id = int.Parse(Console.ReadLine());

                repositorio.Remover(id);
            }
        }
    
}
