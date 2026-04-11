using System.ComponentModel.DataAnnotations;

namespace BibliotecaAPIN2.Entidades
{
    public class Libro
    {
        public int Id { get; set; }
        [Required]
        [StringLength(250, ErrorMessage = "El campo {0} debe tener {1} caracteres menos")]
        public required string Titulo { get; set; }
        public int AutorId { get; set; } // Clave foránea para relacionar el libro con un autor
        public Autor? Autor { get; set; } // Propiedad de navegación para acceder al autor del libro

    }
}
