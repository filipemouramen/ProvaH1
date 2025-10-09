using ProvaH1.Models;

namespace ProvaH1.Repositories
{
    public interface IVotoRepository
    {
        void Adicionar(Voto voto);
        public List<Voto> ObterVotos();
    }
}