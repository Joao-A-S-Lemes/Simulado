using Microsoft.EntityFrameworkCore;

public class AppDataContext : DbContext
{
    public DbSet<Consumidor> Consumidores {get; set;} = null!;
    public DbSet<Fatura> Faturas {get; set;} = null!;
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=Data/Consumidor.db");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Consumidor>()
            .HasIndex(p => p.Cpf)
            .IsUnique();

        modelBuilder.Entity<Fatura>()
            .HasIndex(f => new { f.ConsumidorId, f.Mes, f.Ano })
            .IsUnique();
    }
}