using ProvaH1.Models;


namespace ProvaH1.Services
{
    public interface ICandidatoService
    {
        public List<Candidato> ObterTodos();
        public void Adicionar(Candidato candidato);
    }
}
