using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto
{
   
        public class RepositorioAlunos
        {
            private readonly Conexao conexao;

            public RepositorioAlunos(Conexao con)
            {
                conexao = con;
            }

            public void Listar()
            {
                using (var con = conexao.Abrir())
                {
                    var cmd = new MySqlCommand("SELECT * FROM alunos", con);
                    var leitor = cmd.ExecuteReader();

                    Console.WriteLine("=== LISTA DE ALUNOS ===");

                    while (leitor.Read())
                    {
                        Console.WriteLine($"ID: {leitor["Id"]} | Nome: {leitor["Nome"]} | Idade: {leitor["Idade"]} | Curso: {leitor["Curso"]}");
                    }
                }
            }

            public void Inserir(Aluno aluno)
            {
                using (var con = conexao.Abrir())
                {
                    var cmd = new MySqlCommand(
                        "INSERT INTO alunos (Nome, Idade, Curso) VALUES (@nome, @idade, @curso)", con);

                    cmd.Parameters.AddWithValue("@nome", aluno.Nome);
                    cmd.Parameters.AddWithValue("@idade", aluno.Idade);
                    cmd.Parameters.AddWithValue("@curso", aluno.Curso);

                    cmd.ExecuteNonQuery();

                    Console.WriteLine("Aluno adicionado com sucesso!");
                }
            }

            public void Atualizar(Aluno aluno)
            {
                using (var con = conexao.Abrir())
                {
                    var cmd = new MySqlCommand(
                        "UPDATE alunos SET Nome=@nome, Idade=@idade, Curso=@curso WHERE Id=@id", con);

                    cmd.Parameters.AddWithValue("@nome", aluno.Nome);
                    cmd.Parameters.AddWithValue("@idade", aluno.Idade);
                    cmd.Parameters.AddWithValue("@curso", aluno.Curso);
                    cmd.Parameters.AddWithValue("@id", aluno.Id);

                    cmd.ExecuteNonQuery();

                    Console.WriteLine("Aluno atualizado com sucesso!");
                }
            }

            public void Remover(int id)
            {
                using (var con = conexao.Abrir())
                {
                    var cmd = new MySqlCommand("DELETE FROM alunos WHERE Id=@id", con);
                    cmd.Parameters.AddWithValue("@id", id);

                    cmd.ExecuteNonQuery();

                    Console.WriteLine("Aluno removido com sucesso!");
                }
            }
        }
    }

