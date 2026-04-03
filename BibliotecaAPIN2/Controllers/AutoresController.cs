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

        // Constructor del controlador, se pueden inyectar dependencias aquí
        public AutoresController(ApplicationDbContext context)
        {
            this.context = context;
        }



        [HttpGet]
        public async Task<IEnumerable<Autor>> Get()
        {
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
