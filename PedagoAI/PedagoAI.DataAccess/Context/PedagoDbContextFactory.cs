using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace PedagoAI.DataAccess.Context;

public class PedagoDbContextFactory : IDesignTimeDbContextFactory<PedagoDbContext>
{
    public PedagoDbContext CreateDbContext(string[] args)
    {
        var connectionString =
            Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
            ?? "Server=(localdb)\\mssqllocaldb;Database=PedagoAIDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True";

        var optionsBuilder = new DbContextOptionsBuilder<PedagoDbContext>();
        optionsBuilder.UseSqlServer(connectionString);

        return new PedagoDbContext(optionsBuilder.Options);
    }
}
