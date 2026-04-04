using BibliotecaAPIN2.Entidades;

namespace BibliotecaAPIN2

{
    //Clase que implementa la interfaz IRepositorioValores para obtener los valores desde una base de datos Oracle
    public class RepositorioValoresOracle : IRepositorioValores
    {
        public IEnumerable<Valor> ObtenerValores()
        {
            return new List<Valor>
            {
                new Valor { Id = 1, Nombre = "Valor Oracle 1" },
                new Valor { Id = 2, Nombre = "Valor Oracle 2" }
            };
        }
    }
}
