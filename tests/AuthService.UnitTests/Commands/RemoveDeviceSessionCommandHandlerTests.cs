using System;
using System.Threading;
using System.Threading.Tasks;
using AuthService.Application.Auth.Commands.RemoveDeviceSession;
using AuthService.Application.Common.Interfaces;
using AuthService.Domain.Entities;
using AuthService.Infrastructure.Persistence;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace AuthService.UnitTests.Commands;

public class RemoveDeviceSessionCommandHandlerTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly Mock<IPasswordHasher> _passwordHasherMock;
    private readonly Mock<ITokenService> _tokenServiceMock;
    private readonly RemoveDeviceSessionCommandHandler _handler;

    public RemoveDeviceSessionCommandHandlerTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);
        _context.Database.EnsureCreated();

        _passwordHasherMock = new Mock<IPasswordHasher>();
        _tokenServiceMock = new Mock<ITokenService>();

        _handler = new RemoveDeviceSessionCommandHandler(_context, _passwordHasherMock.Object, _tokenServiceMock.Object);
    }

    [Fact]
    public async Task Handle_WithCorrectPassword_RevokesSessionsSuccessfully()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new User
        {
            Id = userId,
            Username = "testuser",
            Email = "user@demo.com",
            PasswordHash = "hashed_password",
            RowStatus = true,
            Status = true
        };
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        _passwordHasherMock.Setup(x => x.VerifyPassword("password123", "hashed_password")).Returns(true);

        var command = new RemoveDeviceSessionCommand(userId, "password123");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().BeTrue();
        _tokenServiceMock.Verify(x => x.RevokeRefreshTokenAsync(userId.ToString()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithIncorrectPassword_ThrowsArgumentException()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new User
        {
            Id = userId,
            Username = "testuser",
            Email = "user@demo.com",
            PasswordHash = "hashed_password",
            RowStatus = true,
            Status = true
        };
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        _passwordHasherMock.Setup(x => x.VerifyPassword("wrong_password", "hashed_password")).Returns(false);

        var command = new RemoveDeviceSessionCommand(userId, "wrong_password");

        // Act
        Func<Task> action = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await action.Should().ThrowAsync<ArgumentException>().WithMessage("Incorrect password verification.");
        _tokenServiceMock.Verify(x => x.RevokeRefreshTokenAsync(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WithNonExistentUser_ReturnsFalse()
    {
        // Arrange
        var command = new RemoveDeviceSessionCommand(Guid.NewGuid(), "password123");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().BeFalse();
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}
