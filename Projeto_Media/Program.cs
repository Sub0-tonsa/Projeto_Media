using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto_Media
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1° passo - Variaveis
            string NomeAluno;
            float n1, n2, n3, n4, media;

            //2° passo - Entrada de dados

            Console.WriteLine("Seja bem vindo ao Boletim Virtual");

            Console.Write("Digite o nome so Aluno: ");
            NomeAluno = Console.ReadLine();

            Console.Write("Digite sua primeira Nota: ");
            n1 = float.Parse(Console.ReadLine());
            Console.Write("Digite sua segunda Nota: ");
            n2 = float.Parse(Console.ReadLine());
            Console.Write("Digite sua terceira Nota: ");
            n3 = float.Parse(Console.ReadLine());
            Console.Write("Digite sua quarta Nota: ");
            n4 = float.Parse(Console.ReadLine());

            //3° passo - Processamento

            media = (n1 + n2 + n3 + n4) / 4;

            //4° passo - Saida 

            Console.WriteLine($"Seu nome é {NomeAluno}, e sua media é {media}. Então você está ");

            if (media >= 5)
            {
                Console.Write("Aprovado.");
            }

            else if (media  >= 3 && media <= 4)
            {
                Console.Write("de Recuperação.");
            }

            else
            {
                Console.Write("Reprovado.");
            }

        }
    }
}
