using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProvaH1.Models;
using ProvaH1.Repositories;
using ProvaH1.Services;


namespace ProvaH1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CandidatoController : ControllerBase
    {
        private readonly ICandidatoService _candidatoService;
        private readonly IVotoService _votoService;

        public CandidatoController(ICandidatoService candidatoService, IVotoService votoService)
        {
            _candidatoService = candidatoService;
            _votoService = votoService;
        }

        // agora vou fazer os métodos para add os candidatos

        [HttpPost("candidatos")]
        public IActionResult AdicionarCandidato([FromBody] Candidato candidato)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var resultado = _candidatoService.Adicionar(candidato);

            return Ok(resultado);
        }

        // estou listando os candidatos

        [HttpGet("candidatos")]
        public IActionResult ObterCandidatos()
        {
            return Ok(_candidatoService.ObterTodos());
        }

        // registrando o voto dos candidatos

        [HttpPost]
        public async Task<IActionResult> RegistrarVoto([FromBody] Voto voto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                await _votoService.RegistrarVoto(voto);
                return CreatedAtAction(nameof(RegistrarVoto), voto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Ocorreu um erro interno ao registrar o voto.");
            }
        }

        // obtendo os votos dos candidatos

        [HttpGet("votos/{numeroCandidato}")]
        public IActionResult ObterVotosPorCandidato(int numeroCandidato)
        {
            var votos = _votoService.ObterVotos(numeroCandidato);
            return Ok(votos);
        }
    }
}