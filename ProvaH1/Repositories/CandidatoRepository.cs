using System.Collections.Generic;
using ProvaH1.Models;
using System.Linq;


namespace ProvaH1.Repositories
{
    public class CandidatoRepository : ICandidatoRepository
    {
        private static List<Candidato> candidatos = new List<Candidato>();

        public List<Candidato> ObterTodos()
        {
            return candidatos.ToList();
        }

        public Candidato ExisteNumCandidato(int numero)
        {
            return candidatos.Find(c => c.Numero == numero);
        }
        public void Adicionar(Candidato candidato)
        {
            candidatos.Add(candidato);
        }

    }
}