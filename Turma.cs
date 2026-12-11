using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Projeto3
{
    public class Turma
    {
        public List<Aluno> alunos = new List<Aluno>();


        public void Cadastrar(Aluno a)
        {
            alunos.Add(a);
        }

        public List<Aluno> ListarAlunos()
        {
            return alunos;
        }

        public Aluno? Buscar(string nome)
        {
            for(int i = 0; i < alunos.Count(); i++)
            {
                if(alunos[i].Name.ToLower() == nome.ToLower())
                {                    
                    return alunos[i];
                }
            }
            return null;   
        }
    }
}