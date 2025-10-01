using System.ComponentModel.DataAnnotations;

namespace ProvaH1.Models
{
    public class Candidato
    {
        [Required]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Nome deve ter entre 3 a 50 caracteres.")]
        public string Nome { get; set; }

        [Required]
        [EmailAddress(ErrorMessage = "Email inválido.")]
        public string Email { get; set; }

        [Required]
        [Range(1, 8, ErrorMessage = "Turma deve ser entre 1 e 8.")]
        public int Turma { get; set; }

        [Required]
        [StringLength(500, ErrorMessage = "Descrição da proposta deve ter no máximo 500 caracteres.")]
        public string Proposta { get; set; }

        [Required]
        [Range(10, 99, ErrorMessage = "Número do candidato deve ser entre 10 e 99.")]
        public int Numero { get; set; }
    }

    public class Voto
    {
        [Required]
        public string RAAluno { get; set; }

        [Required]
        public DateTime DataVoto { get; set; } = DateTime.Now;

        [Required]
        [Range(10, 99, ErrorMessage = "Número do candidato inválido.")]
        public int NumeroCandidato { get; set; }
    }
}