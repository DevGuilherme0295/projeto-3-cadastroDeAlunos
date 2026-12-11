using Projeto3;
using System;
using System.Runtime.Intrinsics.Arm;

Turma turma = new Turma();


string entrada;
do
{
    Console.Clear();
    Console.WriteLine("=== CADASTRO DE ALUNOS ===");
    Console.WriteLine("1 - Cadastrar | 2 - Listar | 3 - Buscar | 0 - Sair");
    entrada = Console.ReadLine();   

    if (Menu.TryParse(entrada, out Menu numero))
    {
        Console.WriteLine($"Escolha: {numero}");

        switch (numero)
        {
            case Menu.Cadastro:
                Console.Write($"Digite o nome do aluno: ");
                string name = Console.ReadLine();
                Console.Write($"1º nota: ");
                double n1 = double.Parse(Console.ReadLine());
                Console.Write($"2º nota: ");
                double n2 = double.Parse(Console.ReadLine());
                Console.Write($"3º nota: ");
                double n3 = double.Parse(Console.ReadLine());
                Aluno a = new Aluno(name, n1, n2, n3);
                turma.Cadastrar(a);
                break;

            case Menu.Listar:
                if (turma.ListarAlunos().Count() == 0)
                {
                    Console.WriteLine($"Nenhum aluno cadastrado.");
                }
                else
                {
                    foreach (Aluno aluno in turma.ListarAlunos())
                    {
                        Console.WriteLine($"{aluno.Name} | média {aluno.Media():F1} | {aluno.Situacao()}");
                    }
                }
                Console.WriteLine($"Pressione Enter...");
                Console.ReadLine();
                break;

            case Menu.Buscar:
                Console.Write($"Digite o nome do aluno: ");
                string nome = Console.ReadLine();
                Aluno busca;
                if (turma.Buscar(nome) != null)
                {
                    busca = turma.Buscar(nome);
                    Console.WriteLine($"{busca.Name} | média {busca.Media():F1} | {busca.Situacao()}");
                }
                else
                {
                    Console.WriteLine($"Nenhum aluno encontrado");
                }
                Console.WriteLine($"Pressione Enter...");
                Console.ReadLine();
                break;

            case Menu.Sair:
                
                break;

            default:
                Console.WriteLine($"Opção inválida");
                Console.ReadLine();
                break;
        }
    }
    else
    {
        Console.WriteLine($"Entrada inválida.");
        Console.ReadLine();
    }
} while(entrada != "0");



