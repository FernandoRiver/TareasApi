using Microsoft.EntityFrameworkCore;
using TareasApi.Models.Dto;
using TareasApi.Models.Entity;
using Task = TareasApi.Models.Entity.Task;

namespace TareasApi.DB
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Prioridad> Prioridades { get; set; }
        public DbSet<Estatus> Estatus { get; set; }
        public DbSet<Task> Task { get; set; }
        public DbSet<TareasPendientesDto> TareasPendientes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Usuario>().ToTable("Usuario");
            modelBuilder.Entity<Prioridad>().ToTable("Prioridad");
            modelBuilder.Entity<Estatus>().ToTable("Estatus");
            modelBuilder.Entity<Task>().ToTable("Task", tb => tb.HasTrigger("TRG_Tarea_CambioEstatus"));
            modelBuilder.Entity<Task>().HasQueryFilter(t => !t.Eliminado);
            modelBuilder.Entity<TareasPendientesDto>().HasNoKey();
        }
    }
}
