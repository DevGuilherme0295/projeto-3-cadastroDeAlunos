using System;

namespace Projeto3
{
    public class Aluno
    {
        public string Name = "";
        public double Nota1 = 0.0;
        public double Nota2 = 0.0;
        public double Nota3 = 0.0;

        public Aluno(){}

        public Aluno(string name, double n1, double n2, double n3)
        {
            Name = name;
            Nota1 = n1;
            Nota2 = n2;
            Nota3 = n3;
        }

        public double Media()
        {
            return (((Nota1 + Nota2)/2.0) + Nota3)/2.0;
        }

        public void Situacao()
        {
            if(Media() >= 7.0)
            {
                Console.WriteLine("Aprovado!");
            }
            else if(Media() >= 5)
            {
                Console.WriteLine("Recuperação!");
            }
            else
            {
                Console.WriteLine("Reprovado.");
            }
        }
    }
}