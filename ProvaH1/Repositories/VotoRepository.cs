using ProvaH1.Models;
using System.Collections.Generic;

namespace ProvaH1.Repositories
{
    public class VotoRepository : IVotoRepository
    {
        private static List<Voto> votos = new List<Voto>();

        public void Adicionar(Voto voto)
        {
            votos.Add(voto);
        }
        public List<Voto> ObterVotos()
        {
            return votos;
        }
    }
}