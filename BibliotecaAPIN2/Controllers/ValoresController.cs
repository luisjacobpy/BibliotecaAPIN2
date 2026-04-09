using BibliotecaAPIN2.Entidades;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaAPIN2.Controllers
{
    [ApiController]
    [Route("api/valores")]
    public class ValoresController: ControllerBase
    {
        private readonly IRepositorioValores repositorioValores;
        private readonly ServicioTrnasient transient1;
        private readonly ServicioTrnasient transient2;
        private readonly ServicioScoped scoped1;
        private readonly ServicioScoped scoped2;
        private readonly ServicioSingleton singleton;

        public ValoresController(IRepositorioValores repositorioValores,
            ServicioTrnasient transient1,
            ServicioTrnasient transient2,
            ServicioScoped scoped1,
            ServicioScoped scoped2,
            ServicioSingleton singleton

            ) 
            // En la clase ValoresController se inyecta dos veces el mismo servicio ServicioTrnasient para demostrar que cada vez que se inyecta se crea una nueva instancia, lo que se refleja en los valores de los Guid generados por cada instancia de ServicioTrnasient
        {
            this.repositorioValores = repositorioValores;
            this.transient1 = transient1;
            this.transient2 = transient2;
            this.scoped1 = scoped1;
            this.scoped2 = scoped2;
            this.singleton = singleton;
        }

        [HttpGet("servicios-tiempo-de-vida")]
        public IActionResult GetServiciosTiempoDeVida()
        {
            return Ok(new
            {
                Transients = new
                {
                    Transient1 = transient1.ObtenerGuid,
                    Transient2 = transient2.ObtenerGuid
                },
                Scopeds = new
                {
                    Scoped1 = scoped1.ObtenerGuid,
                    Scoped2 = scoped2.ObtenerGuid
                },
                Singleton = singleton.ObtenerGuid
            }
            );


        } // Fin de HttpGet


        [HttpGet]
        public IEnumerable<Valor> Get()
        {
            // Intancia de la clase RepositorioValores
            return repositorioValores.ObtenerValores();

        }

        [HttpPost]
        public IActionResult Post(Valor valor)
        {
            // Cuando yo inserto un valor quiero poder obtener el valor insertado, es decir, el nombre del valor que acabo de insertar, para eso se hace uso del método InsertarValor del repositorioValores y se le pasa el valor que se quiere insertar, luego se retorna un mensaje indicando que el valor fue insertado correctamente junto con el nombre del valor insertado
            repositorioValores.InsertarValor(valor);
            return Ok($"Valor insertado: {valor.Nombre}");

        }
    } 
} // Fin de la clase ValoresController
