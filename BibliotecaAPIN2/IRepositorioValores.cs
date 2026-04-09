using BibliotecaAPIN2.Entidades;

namespace BibliotecaAPIN2
{
    public interface IRepositorioValores
    {
        void InsertarValor(Valor valor);
        IEnumerable<Valor> ObtenerValores(); // Signatura del método para obtener todos los valores

    }
}
