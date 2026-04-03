using BibliotecaAPIN2.Validaciones;
using System.ComponentModel.DataAnnotations;

namespace BibliotecaAPIN2.Entidades
{
    public class Autor : IValidatableObject
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "El campo {0} es requerido")]
        [StringLength(10, ErrorMessage = "El campo {0} debe tener {1} caracteres o menos")]
       // [PrimeraLetraMayuscula] // Validación personalizada para verificar que la primera letra sea mayúscula
        public required string Nombre { get; set; }
        public List<Libro> Libros { get; set; } = new List<Libro>(); // Propiedad de navegación para acceder a los libros escritos por el autor

        //[Range(18, 120, ErrorMessage = "La edad debe estar entre {1} y {2}")]
        //public int Edad { get; set; }
        //[CreditCard] // Solo valida el formato de la tarjeta de crédito, no verifica si es una tarjeta válida
        //public string? TarjetaDeCredito { get; set; }
        //[Url] // Valida que el valor sea una URL válida
        //public string? URL { get; set; }

        // Vamos a reimplementar la logica de PriomeraLetraMayuscula en el método Validate de la interfaz IValidatableObject, lo que nos permite realizar validaciones personalizadas más complejas
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (!string.IsNullOrEmpty(Nombre))
            { 
            var primeraLetra = Nombre[0].ToString();
                if (primeraLetra != primeraLetra.ToUpper())
                {
                    yield return new ValidationResult("La primera letra debe ser mayúscula", new[] { nameof(Nombre) }); // Devuelve un resultado de validación indicando que la primera letra debe ser mayúscula, asociando el error al campo "Nombre"
                }


            }
        }
    }
}
