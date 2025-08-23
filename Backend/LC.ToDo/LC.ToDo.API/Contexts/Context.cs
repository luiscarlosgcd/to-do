using LC.ToDo.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;

namespace LC.ToDo.API.Contexts
{
    public class Context : DbContext
    {
        public DbSet<Tarea> Tareas { get; set; }
        public Context(DbContextOptions<Context> options): base(options) { }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(Context).Assembly);
            base.OnModelCreating(modelBuilder);
        }
    }
}
