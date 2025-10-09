using ProvaH1.Models;
using ProvaH1.Repositories;
using ProvaH1.Services;

namespace ProvaH1.Services
{
    public class VotoService : IVotoService
    {
        private readonly IVotoRepository _votoRepository;

        public VotoService(IVotoRepository votoRepository)
        {
            _votoRepository = votoRepository;
        }

        public async Task RegistrarVoto(Voto _voto)
        {
            _votoRepository.Adicionar(_voto);
            await Task.CompletedTask;
        }

        public List<Voto> ObterVotos(int NumeroCandidato)
        {
            return _votoRepository.ObterVotos().Where(v => v.NumeroCandidato == NumeroCandidato).ToList();
        }
    }
}