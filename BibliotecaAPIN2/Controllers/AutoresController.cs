using BibliotecaAPIN2.Datos;
using BibliotecaAPIN2.Entidades;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaAPIN2.Controllers
{
    [ApiController] // Controladorer de un Web API
    [Route("api/autores")] // Ruta del controlador, se accede a través de api/autores
        public class AutoresController : ControllerBase
    {
        private readonly ApplicationDbContext context; // Inyección de dependencias para el contexto de la base de datos
        private readonly ILogger<AutoresController> logger; // Lo asignamos como un estado del controlador para poder usarlo en los métodos del controlador

        // Constructor del controlador, se pueden inyectar dependencias aquí
        public AutoresController(ApplicationDbContext context, ILogger<AutoresController> logger)
        {
            this.context = context;
            this.logger = logger;
        }



        [HttpGet]
        public async Task<IEnumerable<Autor>> Get()
        {
            logger.LogTrace("Obtener el listado de autiores");
            logger.LogDebug("Obteniendo el listado de autores");
            logger.LogInformation("Obteniendo el listado de autores"); // Registra un mensaje de información en el log
            logger.LogWarning("Obteniendo el listado de autores");
            logger.LogCritical("Obtenienedo el listado de autores");
            return await context.Autores.ToListAsync(); // Devuelve una lista de autores obtenida de la base de datos de forma asíncrona
        }

        [HttpGet("primero")] // api/autores/primero
        public async Task<Autor> GetPrimerAutor()
        {
            return await context.Autores.FirstAsync(); 
        }


        [HttpGet("{id:int}")] // api/autores/id
        public async Task<ActionResult<Autor>> Get(int id) 
        {
            var autor = await context.Autores
                .Include(x => x.Libros)
                .FirstOrDefaultAsync(x => x.Id == id);
            if (autor is null) 
            {
                return NotFound();
            }
            return autor;
        
        }

        [HttpPost]
        public async Task<ActionResult> Post(Autor autor)
        {
            context.Add(autor); // Agrega el nuevo autor al contexto de la base de datos
            await context.SaveChangesAsync(); // Guarda los cambios en la base de datos de forma asíncrona
            return Ok(); // Devuelve una respuesta HTTP 200 OK

        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult> Put(int id, Autor autor)
        {
            if (id != autor.Id)
            {
                return BadRequest("Los IDs deben de coincidir");    
            }
            context.Update(autor);
            await context.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            var registrosBorrados = await context.Autores.Where(x => x.Id == id).ExecuteDeleteAsync();
            if (registrosBorrados == 0)
            {
                return NotFound();
            }
            return Ok();
        }
    }

} //Namespace de la aplicación,
