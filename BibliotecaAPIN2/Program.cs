using BibliotecaAPIN2.Datos;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography.Xml;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Area de servicios
builder.Services.AddControllers().AddJsonOptions(opciones => opciones.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles); 

    builder.Services.AddDbContext<ApplicationDbContext>(opciones => opciones.UseSqlServer("name=DefaultConection")); // Configuración de la cadena de conexión para Entity Framework Core, se lee del archivo appsettings.json

var app = builder.Build();

// area de middlewares
app.MapControllers();

app.Run();
