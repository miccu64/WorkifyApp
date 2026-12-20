using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Workify.Api.Workout.Database;

internal class WorkoutDbContextDesignTimeFactory : IDesignTimeDbContextFactory<WorkoutDbContext>
{
    public WorkoutDbContext CreateDbContext(string[] args)
    {
        DbContextOptions<WorkoutDbContext> options = new DbContextOptionsBuilder<WorkoutDbContext>()
            .UseNpgsql()
            .Options;

        return new WorkoutDbContext(options);
    }
}