using BibliotecaAPIN2.Datos;
using BibliotecaAPIN2.Entidades;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaAPIN2.Controllers
{
    [ApiController]
    [Route("api/autores")]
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
            // Devuelve una lista de autores obtenida de la base de datos de forma asíncrona
            return await context.Autores.ToListAsync(); 
        }

        [HttpGet("{id:int}", Name ="ObtenerAutor")] // api/autores/id
        
        public async Task<ActionResult<Autor>> Get([FromRoute]int id) 
        {
            var autor = await context.Autores
                .Include(x => x.Libros)
                .FirstOrDefaultAsync(x => x.Id == id);
            if (autor is null) 
            {
                return NotFound();
            }
            return autor; // Devuelve el autor encontrado o una respuesta HTTP 404 Not Found si no se encuentra
            
        }


        [HttpPost]
        public async Task<ActionResult> Post(Autor autor)
        {
            // Agrega el nuevo autor al contexto de la base de datos
            context.Add(autor);

            // Guarda los cambios en la base de datos de forma asíncrona
            await context.SaveChangesAsync();

            // Devuelve una respuesta HTTP 201 Created con la ubicación del recurso creado y el objeto autor en el cuerpo de la respuesta
            return CreatedAtRoute("ObtenerAutor", new { id = autor.Id }, autor);
            // context.Autores.Add(autor); // Ora manera de colocar el context.Add(autor);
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
