using BibliotecaAPIN2.Validaciones;
using System.ComponentModel.DataAnnotations;

namespace BibliotecaAPIN2.Entidades
{
    public class Autor 
    {
        public int Id { get; set; }
        // Nombres
        [Required(ErrorMessage = "El campo {0} es requerido")]
        [StringLength(150, ErrorMessage = "El campo {0} debe tener {1} caracteres o menos")]
        [PrimeraLetraMayuscula] // Validación personalizada para verificar que la primera letra sea mayúscula
        public required string Nombres{ get; set; }

        // Apellidos
        [Required(ErrorMessage = "El campo {0} es requerido")]
        [StringLength(150, ErrorMessage = "El campo {0} debe tener {1} caracteres o menos")]
        [PrimeraLetraMayuscula] // Validación personalizada para verificar que la primera letra sea mayúscula
        public required string Apellidos { get; set; }

        // Identificacion
        [StringLength(20, ErrorMessage = "El campo {0} debe tener {1} caracteres o menos")]
        public string? Identificacion { get; set; }

        public List<Libro> Libros { get; set; } = new List<Libro>(); // Propiedad de navegación para acceder a los libros escritos por el autor
      
    }
}
