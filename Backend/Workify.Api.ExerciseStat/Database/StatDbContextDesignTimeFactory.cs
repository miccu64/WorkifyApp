using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Workify.Api.ExerciseStat.Database;

internal class StatDbContextDesignTimeFactory : IDesignTimeDbContextFactory<StatDbContext>
{
    public StatDbContext CreateDbContext(string[] args)
    {
        DbContextOptions<StatDbContext> options = new DbContextOptionsBuilder<StatDbContext>()
            .UseNpgsql()
            .Options;

        return new StatDbContext(options);
    }
}