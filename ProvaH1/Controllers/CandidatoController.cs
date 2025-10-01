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
        private ICandidatoService _candidatoService;

        public CandidatoController(ICandidatoService candidatoService)
        {
            _candidatoService = candidatoService;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_candidatoService.ObterTodos());
        }

        private readonly IVotoService _votoService;

        public CandidatoController(IVotoService votoService)
        {
            _votoService = votoService;
        }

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
    }
}