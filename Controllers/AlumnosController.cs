using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

//Header: Informacion adicional a la peticion, invlucra el tartado de los datos que se quieren utilizar
//Informacion de navegador: metricas, seguridad de tokens (navegador, ip) para que en ese momento si se quiere cambiar de navegador, haya mayor seguridad, se identifique que no es el navegador que se deberia estra utilizan, evitar inyecciones


namespace MyApp.Namespace
{
    public class Alumno
    {
        public string Nombre { get; set; }
        public int Edad { get; set; }
    }
    [Route("api/[controller]")]
    [ApiController]
    public class AlumnosController : ControllerBase
    {
        static List<Alumno> alumnos = new List<Alumno> {
            new Alumno { Nombre = "Abi", Edad = 21 },
            new Alumno { Nombre = "Frida", Edad = 99 },
            new Alumno { Nombre = "Josie", Edad = 18 }
        };

        [HttpGet]
        public IEnumerable<Alumno> Get() => alumnos;

        //Action result es una accion que va a tener un resultado de tipo string, de otra manera el retorno podria ser cualquier cosa en IActionResult
        
        [HttpGet("{id}")]
        public ActionResult<Alumno> GetById(int id)
        {
            if (id < 0 || id >= alumnos.Count)
            {
                return NotFound("Alumno no encontrado");
            }
            return alumnos[id];
        }

        [HttpGet("info")]
        //public IActionResult Info([FromHeader(Name = "Amor")] string agent) Si en los headers esta Amor entonces regresara su valor osea en este caso "prohibido"
        //ActionResult<string> Si no es inetrfaz necesita un string
        //IActionResult peude ser en base de objetos
        public ActionResult<string> Info([FromHeader(Name = "User-Agent")] string agent)
        {
            if (string.IsNullOrEmpty(agent))
            {
                return NotFound("No encontrado");
            }
            return $"Tu navegador es: {agent}";
        }

        [HttpPost]
        public IActionResult Add([FromBody] Alumno alumno)
        {

            alumnos.Add(alumno);
            return Ok(new
            {
                mensaje = "Alumno agregado correctamente",
                listaActual = alumnos
            }
            );
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Alumno alumnoNuevo) //Aqui este string llegara en la respuesta del body como texto simple, si queremos que llegue de otra forma lo cambiamos 
        {
            if (id < 0 || id >= alumnos.Count())
            {
                return NotFound("Alumno no encontrado");
            }
            string alumnoanterior = alumnos[id].Nombre;
            alumnos[id] = alumnoNuevo;
            return Ok(new
            {
                mensaje = $"el alumno con id: '{id}' ak '{alumnoanterior}' se cambio a {alumnos[id].Nombre}",
                listaActual = alumnos
            });
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            if (id < 0 || id >= alumnos.Count)
            {
                return NotFound("Alumno no encontrado");
            }
            var nombreEliminado = alumnos[id];
            alumnos.RemoveAt(id);

            return Ok(new
            {
                mensaje = $"El alumno '{nombreEliminado.Nombre}' con id: '{id}' se eliminó correctamente",
                listaActual = alumnos
            });
        }

    }
}
