using ProvaH1.Models;


namespace ProvaH1.Services
{
    public interface ICandidatoService
    {
        List<Candidato> ObterTodos();
        Candidato Adicionar(Candidato candidato);
    }
}
