using Microsoft.EntityFrameworkCore;
using RepositorioAPI.Models;

namespace RepositorioAPI.Data
{
    public class RepositorioContext: DbContext
    {
        public RepositorioContext(DbContextOptions<RepositorioContext> options) : base(options)
        {
        }

        public DbSet<Carrera> Carreras => Set<Carrera>();
        public DbSet<Autor> Autores => Set<Autor>();
        public DbSet<Publicacion> Publicaciones => Set<Publicacion>();
        public DbSet<Fichero> Ficheros => Set<Fichero>();
        public DbSet<Usuario> Usuarios => Set<Usuario>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Mapeo explícito de la tabla intermedia
            modelBuilder.Entity<Publicacion>()
                .HasMany(p => p.Autores)
                .WithMany(a => a.Publicaciones)
                .UsingEntity(j => j.ToTable("PublicacionAutores"));

            // Data Seeding: Insertamos las carreras por defecto
            modelBuilder.Entity<Carrera>().HasData(
                new Carrera { id = 1, nombre = "Tecnología Superior en Administración", descripcion = "Repositorio de la carrera de Administración" },
                new Carrera { id = 2, nombre = "Tecnología Superior en Desarrollo de Software", descripcion = "Repositorio de la carrera de Desarrollo de Software" },
                new Carrera { id = 3, nombre = "Asistencia Pedagógica", descripcion = "Repositorio de la carrera de Asistencia Pedagógica" },
                new Carrera { id = 4, nombre = "Teología", descripcion = "Repositorio de la carrera de Teología" }
            );
        }
    }
}
