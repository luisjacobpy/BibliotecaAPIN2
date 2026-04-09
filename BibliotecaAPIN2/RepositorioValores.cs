using BibliotecaAPIN2.Entidades;

namespace BibliotecaAPIN2
{
    public class RepositorioValores: IRepositorioValores // Implementación de la interfaz IRepositorioValores
    {
        public void InsertarValor(Valor valor)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Valor> ObtenerValores()
        {
            return new List<Valor>()
            {
                new Valor() { Id = 1, Nombre = "Valor 1" },
                new Valor() { Id = 2, Nombre = "Valor 2" },
                new Valor() { Id = 3, Nombre = "Valor 3" },
            };
        }
    }
}
