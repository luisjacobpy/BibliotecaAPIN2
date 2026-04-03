using System.ComponentModel.DataAnnotations;

namespace BibliotecaAPIN2.Validaciones
{
    public class PrimeraLetraMayusculaAttribute: ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is null || string.IsNullOrEmpty(value.ToString())) // Si el valor es nulo o una cadena vacía, se considera válido, delegamos la validación de campos requeridos a otras validaciones como [Required] 
            {
                return ValidationResult.Success;
            }


            var valueString = value.ToString()!;
            var primeraLetra = valueString[0].ToString();


            if (primeraLetra != primeraLetra.ToUpper()) // Si la primera letra no es igual a su versión en mayúscula
            {
                return new ValidationResult("La primera letra debe ser mayúscula");
            }
            return ValidationResult.Success;
        }
    }
}
