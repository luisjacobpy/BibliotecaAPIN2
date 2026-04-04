using BibliotecaAPIN2.Entidades;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaAPIN2.Controllers
{
    [ApiController]
    [Route("api/valores")]
    public class ValoresController: ControllerBase
    {
        private readonly IRepositorioValores repositorioValores;

        public ValoresController(IRepositorioValores repositorioValores) // Constructor de la clase ValoresController, se inyecta la dependencia de IRepositorioValores a través del constructor
        {
            this.repositorioValores = repositorioValores;
        }

        [HttpGet]
        public IEnumerable<Valor> Get()
        {
            // Intancia de la clase RepositorioValores
            return repositorioValores.ObtenerValores();

        }        
    }
}
