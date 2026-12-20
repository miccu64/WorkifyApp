using AutoFixture;
using Microsoft.EntityFrameworkCore;
using Workify.Api.Auth.Database;
using Workify.Api.Auth.Models.Entities;
using Workify.Api.Auth.UnitTests.Utils;

namespace Workify.Api.Auth.UnitTests.Tests;

public class AuthDbContextTests
{
    private readonly Fixture _fixture = new();

    [Fact]
    public async Task SaveChangesAsync_Should_Throw_When_Duplicate_Email()
    {
        // Arrange
        using AuthDbContextFactory factory = new();
        IAuthDbContext dbContext = await factory.CreateContext();

        const string email = "a@a";
        List<User> usersWithSameEmail =
        [
            .. _fixture.Build<User>()
                .With(u => u.Email, email)
                .CreateMany(2)
        ];

        // Act / Assert
        dbContext.Users.AddRange(usersWithSameEmail);
        await Assert.ThrowsAsync<DbUpdateException>(() => dbContext.SaveChangesAsync(CancellationToken.None));
    }

    [Fact]
    public async Task SaveChangesAsync_Should_Throw_When_Duplicate_Login()
    {
        // Arrange
        using AuthDbContextFactory factory = new();
        IAuthDbContext dbContext = await factory.CreateContext();

        const string login = "abcd";
        List<User> usersWithSameLogin =
        [
            .. _fixture.Build<User>()
                .With(u => u.Login, login)
                .CreateMany(2)
        ];

        // Act / Assert
        dbContext.Users.AddRange(usersWithSameLogin);
        await Assert.ThrowsAsync<DbUpdateException>(() => dbContext.SaveChangesAsync(CancellationToken.None));
    }
}