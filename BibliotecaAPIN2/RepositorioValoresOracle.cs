using BibliotecaAPIN2.Entidades;

namespace BibliotecaAPIN2

{
    //Clase que implementa la interfaz IRepositorioValores para obtener los valores desde una base de datos Oracle

    public class RepositorioValoresOracle : IRepositorioValores
    {

        private List<Valor> _valores; // Se coloca como un estado de la clase el listado de valores

        // Constructor
        public RepositorioValoresOracle()
        {
            _valores = new List<Valor>
        {
            new Valor { Id = 1, Nombre = "Valor Oracle 1" },
            new Valor { Id = 2, Nombre = "Valor Oracle 2" }

        };
        
        }

        public IEnumerable<Valor> ObtenerValores()
        {
            return _valores;            
        }

        public void InsertarValor(Valor valor) // Metodo publico
        {
            _valores.Add(valor);
        
        }
    }
}
