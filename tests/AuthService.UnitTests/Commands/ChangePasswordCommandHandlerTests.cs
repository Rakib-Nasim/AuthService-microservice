using System;
using System.Threading;
using System.Threading.Tasks;
using AuthService.Application.Auth.Commands.ChangePassword;
using AuthService.Application.Common.Interfaces;
using AuthService.Domain.Entities;
using AuthService.Infrastructure.Persistence;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace AuthService.UnitTests.Commands;

public class ChangePasswordCommandHandlerTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly Mock<IPasswordHasher> _passwordHasherMock;
    private readonly ChangePasswordCommandHandler _handler;

    public ChangePasswordCommandHandlerTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);
        _context.Database.EnsureCreated();

        _passwordHasherMock = new Mock<IPasswordHasher>();

        _handler = new ChangePasswordCommandHandler(_context, _passwordHasherMock.Object);
    }

    [Fact]
    public async Task Handle_WithCorrectOldPassword_ChangesPasswordSuccessfully()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new User
        {
            Id = userId,
            Username = "testuser",
            Email = "user@demo.com",
            PasswordHash = "old_hash",
            RowStatus = true,
            Status = true
        };
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        _passwordHasherMock.Setup(x => x.VerifyPassword("oldpassword", "old_hash")).Returns(true);
        _passwordHasherMock.Setup(x => x.HashPassword("newpassword")).Returns("new_hash");

        var command = new ChangePasswordCommand(userId, "oldpassword", "newpassword");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().BeTrue();

        var updatedUser = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
        updatedUser!.PasswordHash.Should().Be("new_hash");
        updatedUser.UpdatedBy.Should().Be(userId.ToString());
    }

    [Fact]
    public async Task Handle_WithIncorrectOldPassword_ThrowsArgumentException()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new User
        {
            Id = userId,
            Username = "testuser",
            Email = "user@demo.com",
            PasswordHash = "old_hash",
            RowStatus = true,
            Status = true
        };
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        _passwordHasherMock.Setup(x => x.VerifyPassword("wrong_oldpassword", "old_hash")).Returns(false);

        var command = new ChangePasswordCommand(userId, "wrong_oldpassword", "newpassword");

        // Act
        Func<Task> action = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await action.Should().ThrowAsync<ArgumentException>().WithMessage("Incorrect old password.");
    }

    [Fact]
    public async Task Handle_WithNonExistentUser_ReturnsFalse()
    {
        // Arrange
        var command = new ChangePasswordCommand(Guid.NewGuid(), "oldpassword", "newpassword");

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
