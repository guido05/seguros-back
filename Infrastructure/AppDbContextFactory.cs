using Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Infrastructure;

/// <summary>
/// Usado SOLO por las herramientas de diseño de EF Core (dotnet ef migrations add / database update).
/// No participa en la app en tiempo de ejecución real (eso lo sigue manejando AddInfrastructure
/// en Program.cs). Esto existe porque depender de que "dotnet ef" arranque el host completo de la
/// app para leer la configuración es poco confiable entre distintas terminales/sistemas operativos.
///
/// Lee la connection string DIRECTO de la variable de entorno del proceso, sin pasar por IConfiguration,
/// así no hay ambigüedad de dónde la está buscando.
/// </summary>
public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection");
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

        if (!string.IsNullOrWhiteSpace(connectionString))
        {
            Console.WriteLine("[AppDbContextFactory] Usando PostgreSQL (se encontró ConnectionStrings__DefaultConnection).");
            optionsBuilder.UseNpgsql(connectionString);
        }
        else
        {
            Console.WriteLine("[AppDbContextFactory] ConnectionStrings__DefaultConnection no está seteada -> usando SQLite local (seguros.db).");
            optionsBuilder.UseSqlite("Data Source=seguros.db");
        }

        return new AppDbContext(optionsBuilder.Options);
    }
}