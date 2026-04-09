namespace BibliotecaAPIN2.Middlewares
{


    
    public class BloqueaPeticionMidleware
    {


        private readonly RequestDelegate next;
        public BloqueaPeticionMidleware(RequestDelegate next)
        {
            this.next = next;
        }

        public async Task InvokeAsync(HttpContext contexto)
        {
            if (contexto.Request.Path == "/ruta-protegida")
            {
                var logger = contexto.RequestServices.GetRequiredService<ILogger<Program>>();
                logger.LogWarning("Intento de acceso a la ruta protegida"); // Registra un mensaje de advertencia en el log
                contexto.Response.StatusCode = 401; // Establece el código de estatus de la respuesta a 401 (No Autorizado)
                await contexto.Response.WriteAsJsonAsync(new { mensaje = "No estás autorizado para acceder a esta ruta" }); // Retorna una respuesta JSON con un mensaje de error
            }
            else
            {
                await next.Invoke(contexto); // Invoca el siguiente middleware en la cadena de middlewares
            }

        }

    }
    // Clase estática para definir un método de extensión que permita agregar el middleware al pipeline de la aplicación
    public static class BloqueaPeticionMiddlewareExtensions
    {
        // Método de extensión para agregar el middleware al pipeline de la aplicación
        public static IApplicationBuilder UseBloquePeticion(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<BloqueaPeticionMidleware>(); // Agrega el middleware LogueaPeticionMiddleware al pipeline de la aplicación
        }
    }
}
