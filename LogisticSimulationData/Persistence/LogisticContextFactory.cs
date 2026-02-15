using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace LogisticSimulationData.Persistence;

public class LogisticContextFactory : IDesignTimeDbContextFactory<LogisticContext>
{
    public LogisticContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<LogisticContext>();

        options.UseSqlServer(
            "Server=localhost;Initial Catalog=LogisticSimulation;Trusted_Connection=True;TrustServerCertificate=True;Integrated Security=True;");
        return new LogisticContext(options.Options);
    }
}