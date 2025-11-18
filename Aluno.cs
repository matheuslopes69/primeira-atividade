using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto
{
   
        public class Aluno
        {
            public int Id { get; set; }
            public string Nome { get; set; }
            public int Idade { get; set; }
            public string Curso { get; set; }

            // Construtor para novo aluno (sem ID)
            public Aluno(string nome, int idade, string curso)
            {
                Nome = nome;
                Idade = idade;
                Curso = curso;
            }

            // Construtor para atualizações (com ID)
            public Aluno(int id, string nome, int idade, string curso)
            {
                Id = id;
                Nome = nome;
                Idade = idade;
                Curso = curso;
            }
        }
    }

