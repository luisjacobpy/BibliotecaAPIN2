using Microsoft.AspNetCore.Mvc;

namespace BibliotecaAPIN2.Controllers
{
    [ApiController]
    [Route("api/valores")]
    public class ValoresController: ControllerBase
    {
        [HttpGet]
        public IEnumerable<Valor> Get()
        {



        }

        
    }
}
