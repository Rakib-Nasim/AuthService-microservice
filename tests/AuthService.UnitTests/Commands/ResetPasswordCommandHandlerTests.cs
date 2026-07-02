using System;
using System.Threading;
using System.Threading.Tasks;
using AuthService.Application.Auth.Commands.ResetPassword;
using AuthService.Application.Common.Interfaces;
using AuthService.Domain.Entities;
using AuthService.Infrastructure.Persistence;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace AuthService.UnitTests.Commands;

public class ResetPasswordCommandHandlerTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly Mock<IPasswordHasher> _passwordHasherMock;
    private readonly Mock<ITokenService> _tokenServiceMock;
    private readonly ResetPasswordCommandHandler _handler;

    public ResetPasswordCommandHandlerTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);
        _context.Database.EnsureCreated();

        _passwordHasherMock = new Mock<IPasswordHasher>();
        _tokenServiceMock = new Mock<ITokenService>();

        _handler = new ResetPasswordCommandHandler(_context, _passwordHasherMock.Object, _tokenServiceMock.Object);
    }

    [Fact]
    public async Task Handle_WithValidToken_ResetsPasswordAndRevokesSessions()
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = "testuser",
            Email = "test_reset@demo.com",
            PasswordHash = "old_hash",
            RowStatus = true,
            Status = true
        };
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        _tokenServiceMock.Setup(x => x.GetResetTokenAsync("test_reset@demo.com")).ReturnsAsync("123456");
        _passwordHasherMock.Setup(x => x.HashPassword("newpassword")).Returns("new_hash");

        var command = new ResetPasswordCommand("test_reset@demo.com", "123456", "newpassword");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().BeTrue();

        var updatedUser = await _context.Users.FirstOrDefaultAsync(u => u.Id == user.Id);
        updatedUser!.PasswordHash.Should().Be("new_hash");
        updatedUser.UpdatedBy.Should().Be("password-reset");

        _tokenServiceMock.Verify(x => x.DeleteResetTokenAsync("test_reset@demo.com"), Times.Once);
        _tokenServiceMock.Verify(x => x.RevokeRefreshTokenAsync(user.Id.ToString()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithInvalidToken_ThrowsArgumentException()
    {
        // Arrange
        _tokenServiceMock.Setup(x => x.GetResetTokenAsync("user@demo.com")).ReturnsAsync("999999"); // different token

        var command = new ResetPasswordCommand("user@demo.com", "123456", "newpassword");

        // Act
        Func<Task> action = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await action.Should().ThrowAsync<ArgumentException>()
            .WithMessage("Invalid or expired password reset token.");
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}
