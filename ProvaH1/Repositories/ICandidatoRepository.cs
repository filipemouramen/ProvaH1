using System.Collections.Generic;
using ProvaH1.Models;

namespace ProvaH1.Repositories
{
    public interface ICandidatoRepository
    {
        List<Candidato> ObterTodos();
        void Adicionar(Candidato _candidato);

        Candidato ExisteNumCandidato(int numero);
    }
}
