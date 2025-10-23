using MiApi;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MyApp.Namespace
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContadorController : ControllerBase
    {
        private readonly IContadorService _contador1;
        private readonly IContadorService _contador2;

        public ContadorController(IContadorService contador1, IContadorService contador2)
        {
            _contador1 = contador1;
            _contador2 = contador2;
        }

        [HttpGet]
        public IActionResult obtenerNumero()
        {
            return Ok(new
            {
                PrimerValor = _contador1.ObtenerValor(),
                SegundoValor = _contador2.ObtenerValor()
            });
        }
    }
}
