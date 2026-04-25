using Microsoft.AspNetCore.Mvc;
using MinhaApi.Models;
using MinhaApi.Services;

namespace MinhaApi.Controllers
{
    [ApiController]
    [Route("buscacep")]
    public class CepController : ControllerBase
    {
        private readonly CepService _cepService;

        public CepController(CepService cepService)
        {
            _cepService = cepService;
        }

        [HttpGet("{cep}")]
        public async Task<ActionResult<CepResponse>> Get(string cep)
        {
            var result = await _cepService.BuscarCepAsync(cep);
            if (result == null) return NotFound(new ProblemDetails
                                {
                                    Title = "CEP não encontrado",
                                    Detail = $"O CEP '{cep}' não foi localizado.",
                                    Status = StatusCodes.Status404NotFound,
                                    Instance = HttpContext.Request.Path
                                });
            return Ok(result);
        }
    }
}