using ProvaH1.Models;
using System.Collections.Generic;

namespace ProvaH1.Repositories
{
    public class VotoRepository
    {
        private static List<Voto> votos = new List<Voto>();

        public List<Voto> ObterVotos()
        {
            return votos;
        }
    }
}