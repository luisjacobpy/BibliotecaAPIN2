namespace BibliotecaAPIN2.Middlewares
{
    public class LogueaPeticionMiddleware
    {


        private readonly RequestDelegate next;
        // Constructor
        public LogueaPeticionMiddleware(RequestDelegate next)
        {
            this.next = next;
        }

        // Método InvokeAsync que se ejecuta para cada petición HTTP, recibe el contexto de la petición como parámetro
        public async Task InvokeAsync(HttpContext contexto)
        {
            // viene la peticion
            var logger = contexto.RequestServices.GetRequiredService<ILogger<Program>>();
            logger.LogInformation($"Peticion: {contexto.Request.Method} {contexto.Request.Path}");

            await next.Invoke(contexto); // Invoca el siguiente middleware en la cadena de middlewares, lo que permite que la petición continúe su procesamiento

            // Se va la respuesta
            logger.LogInformation($"Respuesta: {contexto.Response.StatusCode}");

        }

    }

    // Clase estática para definir un método de extensión que permita agregar el middleware al pipeline de la aplicación
    public static class LogueaPeticionMiddlewareExtensions 
    {
        // Método de extensión para agregar el middleware al pipeline de la aplicación
        public static IApplicationBuilder UseLogueaPeticion(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<LogueaPeticionMiddleware>(); // Agrega el middleware LogueaPeticionMiddleware al pipeline de la aplicación
        }
    }
}
