using Microsoft.EntityFrameworkCore;

public class AppDataContext : DbContext
{
    public DbSet<Consumidor> Consumidores {get; set;} = null!;
    public DbSet<Fatura> Faturas {get; set;} = null!;
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=Data/Consumidor.db");
    }
}