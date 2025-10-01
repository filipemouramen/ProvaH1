using System.Collections.Generic;
using ProvaH1.Models;


namespace ProvaH1.Repositories
{
    public class CandidatoRepository
    {
        private static List<Candidato> candidatos = new List<Candidato>();

        public List<Candidato> ObterTodos()
        {
            return candidatos;
        }

        public void Adicionar(Candidato candidato)
        {
            candidatos.Add(candidato);
        }
    }
}
