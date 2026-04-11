using BibliotecaAPIN2;
using BibliotecaAPIN2.Datos;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography.Xml;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Area de servicios



builder.Services.AddControllers().AddJsonOptions(opciones => opciones.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles); 

builder.Services.AddDbContext<ApplicationDbContext>(opciones => 
opciones.UseSqlServer("name=DefaultConection")); // Configuración de la cadena de conexión para Entity Framework Core, se lee del archivo appsettings.json

var app = builder.Build();

// area de middlewares


app.Use(async (contexto, next) =>
{
    // Middleware para manejar errores de forma global, es decir, si ocurre un error en cualquier parte de la aplicación, este middleware lo va a capturar y va a retornar una respuesta con el mensaje de error y el código de estatus 500
    try
    {
        await next.Invoke(); // Invoca el siguiente middleware en la cadena de middlewares
    }
    catch (Exception ex)
    {
        var logger = contexto.RequestServices.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Ocurrió un error inesperado"); // Registra el error en el log
        contexto.Response.StatusCode = 500; // Establece el código de estatus de la respuesta a 500 (Error Interno del Servidor)
        await contexto.Response.WriteAsJsonAsync(new { mensaje = "Ocurrió un error inesperado" }); // Retorna una respuesta JSON con un mensaje de error
    }
});


app.MapControllers();

app.Run();
