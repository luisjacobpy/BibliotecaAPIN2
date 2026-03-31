using BibliotecaAPIN2.Entidades;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaAPIN2.Datos
{
    public class ApplicationDbContext : DbContext // Contexto de la base de datos en Entity Framework Core
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {

        }
        public DbSet<Autor> Autores { get; set; } // Propiedad que representa la tabla de autores en la base de datos, permite realizar operaciones CRUD sobre los autores
        public DbSet<Libro> Libros { get; set; } // Propiedad que representa la tabla de libros en la base de datos, permite realizar operaciones CRUD sobre los libros

    }
}