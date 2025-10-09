using ProvaH1.Models;
using ProvaH1.Repositories;
using System.Collections.Generic;

namespace ProvaH1.Services
{
    public class CandidatoService : ICandidatoService
    {
        private readonly ICandidatoRepository _candidatoRepository;

        public CandidatoService(ICandidatoRepository candidatoRepository)
        {
            _candidatoRepository = candidatoRepository;
        }

        public List<Candidato> ObterTodos()
        {
            return _candidatoRepository.ObterTodos();
        }

        public Candidato Adicionar(Candidato candidato)
        {
            var candidatoExistente = _candidatoRepository.ExisteNumCandidato(candidato.Numero);
            if (candidatoExistente != null)
            {
                throw new Exception("Número do candidato ja existe.");
            }

            _candidatoRepository.Adicionar(candidato);
            return candidato;
        }
    }
}