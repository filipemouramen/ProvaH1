using System.Collections.Generic;
using ProvaH1.Models;

namespace ProvaH1.Repositories
{
    public interface ICandidatoRepository
    {
        public List<Candidato> ObterTodos();
        public void Adicionar(Candidato _candidato);


    }
}
