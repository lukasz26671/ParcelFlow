using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ParcelFlow.Infrastructure.Persistence;

public sealed class ParcelFlowDbContextFactory : IDesignTimeDbContextFactory<ParcelFlowDbContext>
{
    public ParcelFlowDbContext CreateDbContext(string[] args)
    {
        var connectionString =
            Environment.GetEnvironmentVariable("ConnectionStrings__ParcelFlow")
            ?? @"Server=.\SQLEXPRESS;Database=ParcelFlow;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=True";

        var options = new DbContextOptionsBuilder<ParcelFlowDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new ParcelFlowDbContext(options);
    }
}
