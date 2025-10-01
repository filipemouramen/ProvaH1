using ProvaH1.Models;


namespace ProvaH1.Services
{
    public interface IVotoService
    {
        Task RegistrarVoto(Voto voto);
        public List<Voto> ObterVotos(int NumeroCandidato);
    }
}
