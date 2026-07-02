using System;
using System.Threading;
using System.Threading.Tasks;
using AuthService.Application.Auth.Commands.Register;
using AuthService.Application.Common.Interfaces;
using AuthService.Domain.Entities;
using AuthService.Infrastructure.Persistence;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace AuthService.UnitTests.Commands;

public class RegisterUserCommandHandlerTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly Mock<IPasswordHasher> _passwordHasherMock;
    private readonly RegisterUserCommandHandler _handler;

    public RegisterUserCommandHandlerTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);
        _context.Database.EnsureCreated();

        _passwordHasherMock = new Mock<IPasswordHasher>();

        _handler = new RegisterUserCommandHandler(_context, _passwordHasherMock.Object);
    }

    [Fact]
    public async Task Handle_WithValidRequest_RegistersUserAndLinksDefaultRole()
    {
        // Arrange
        _passwordHasherMock.Setup(x => x.HashPassword("plainpassword")).Returns("hashed_secure_pwd");

        var command = new RegisterUserCommand("newuser", "plainpassword", "new@demo.com", "1234567890");

        // Act
        var userId = await _handler.Handle(command, CancellationToken.None);

        // Assert
        userId.Should().NotBeEmpty();

        var registeredUser = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
        registeredUser.Should().NotBeNull();
        registeredUser!.Username.Should().Be("newuser");
        registeredUser.PasswordHash.Should().Be("hashed_secure_pwd");
        registeredUser.Email.Should().Be("new@demo.com");
        registeredUser.PhoneNumber.Should().Be("1234567890");

        // Verify default "User" role link (ID is seeded in ApplicationDbContext as 44444444-4444-4444-4444-444444444444)
        var userRoleLink = await _context.UserRoles.FirstOrDefaultAsync(ur => ur.UserId == userId);
        userRoleLink.Should().NotBeNull();
        userRoleLink!.RoleId.Should().Be(new Guid("44444444-4444-4444-4444-444444444444"));
    }

    [Fact]
    public async Task Handle_WithExistingUsername_ThrowsException()
    {
        // Arrange
        var existingUser = new User
        {
            Id = Guid.NewGuid(),
            Username = "existinguser",
            PasswordHash = "somehash",
            Email = "existing@demo.com",
            RowStatus = true,
            Status = true
        };
        _context.Users.Add(existingUser);
        await _context.SaveChangesAsync();

        var command = new RegisterUserCommand("existinguser", "password123", "new@demo.com");

        // Act
        Func<Task> action = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await action.Should().ThrowAsync<Exception>().WithMessage("Username 'existinguser' is already taken.");
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}
