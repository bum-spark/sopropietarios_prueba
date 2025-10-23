using MiApi;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MyApp.Namespace
{
    [Route("api/[controller]")]
    [ApiController]
    public class SaludoController : ControllerBase
    {
        private readonly ISaludoService _saludoService;

        public SaludoController(ISaludoService saludoService)
        {
            _saludoService = saludoService;
        }

        [HttpGet("{nombre}")]
        public IActionResult GetSaludo(string nombre)
        {
            var mensaje = _saludoService.Saludar(nombre);
            return Ok(mensaje);
        }
    }
}
