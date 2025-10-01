using ProvaH1.Models;
using ProvaH1.Repositories;
using ProvaH1.Services;

namespace ProvaH1.Services
{
    public class VotoService : IVotoService
    {
        private static readonly List<Voto> _votos = new List<Voto>();

        public async Task RegistrarVoto(Voto voto)
        {
            _votos.Add(voto);
            await Task.CompletedTask;
        }

        public List<Voto> ObterVotos(int NumeroCandidato)
        {
            throw new NotImplementedException();
        }
    }
}