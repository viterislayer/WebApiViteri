using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Alumno> Alumnos { get; set; }

    //NUEVO NO BORRES NADA
    public DbSet<MantenimientoAvion> Mantenimientos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Alumno>().ToTable("vieri_lopez_3479");

        //  NUEVO
        modelBuilder.Entity<MantenimientoAvion>().ToTable("vieri mantenimiento");
    }
}