using System.ComponentModel.DataAnnotations;

namespace BibliotecaAPIN2.Entidades
{
    public class Autor
    {
        public int Id { get; set; }
        [Required]// Para indicar que el campo es obligatorio a ASP.NET Core
        public required string Nombre { get; set; }
        public List<Libro> Libros { get; set; } = new List<Libro>(); // Propiedad de navegación para acceder a los libros escritos por el autor
    }
}
