using ProvaH1.Models;
using ProvaH1.Repositories;

namespace ProvaH1.Services
{
    public class CandidatoService : ICandidatoService
    {
        private readonly ICandidatoService _candidatoService;

        public CandidatoService(ICandidatoService candidatoService)
        {
            _candidatoService = candidatoService;
        }

        public List<Candidato> ObterTodos()
        {
            return _candidatoService.ObterTodos();
        }

        public void Adicionar(Candidato candidato)
        {
            _candidatoService.Adicionar(candidato);
        }
    }
}