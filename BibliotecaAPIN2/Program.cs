using BibliotecaAPIN2;
using BibliotecaAPIN2.Datos;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography.Xml;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Area de servicios
builder.Services.AddTransient<ServicioTrnasient>(); // Registro de la clase ServicioTrnasient 
builder.Services.AddScoped<ServicioScoped>(); // Registro de la clase ServicioScoped
builder.Services.AddSingleton<ServicioSingleton>(); // Registro de la clase ServicioSingleton


//builder.Services.AddTransient<IRepositorioValores, RepositorioValores>(); //Registro de la implementación de la interfaz IRepositorioValores en el contenedor de dependencias, se utiliza AddTransient para crear una nueva instancia cada vez que se solicita 

builder.Services.AddTransient<IRepositorioValores, RepositorioValoresOracle>(); // Registro de la implementación de la interfaz IRepositorioValores en el contenedor de dependencias, se utiliza AddTransient para crear una nueva instancia cada vez que se solicita, en este caso se registra la implementación RepositorioValoresOracle

builder.Services.AddControllers().AddJsonOptions(opciones => opciones.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles); 

builder.Services.AddDbContext<ApplicationDbContext>(opciones => opciones.UseSqlServer("name=DefaultConection")); // Configuración de la cadena de conexión para Entity Framework Core, se lee del archivo appsettings.json

var app = builder.Build();

// area de middlewares
app.MapControllers();

app.Run();
