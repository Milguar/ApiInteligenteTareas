using ApiTareas2.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiTareas2.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Tarea> Tareas { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Tarea>(entity =>
        {
            entity.HasKey(t => t.Id);
            
            entity.Property(t => t.Titulo)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(t => t.Descripcion)
                .HasMaxLength(2000);

            entity.Property(t => t.Estado)
                .HasConversion<int>();

            entity.Property(t => t.Prioridad)
                .HasConversion<int>();

            entity.Property(t => t.FechaCreacion)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.Property(t => t.FechaVencimiento)
                .IsRequired();
        });
    }
}
