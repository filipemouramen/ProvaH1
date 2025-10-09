using System.ComponentModel.DataAnnotations;

namespace ProvaH1.Models
{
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