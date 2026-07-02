using System;
using System.Threading;
using System.Threading.Tasks;
using AuthService.Application.Auth.Commands.ForgotPassword;
using AuthService.Application.Common.Interfaces;
using AuthService.Domain.Entities;
using AuthService.Infrastructure.Persistence;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace AuthService.UnitTests.Commands;

public class ForgotPasswordCommandHandlerTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly Mock<IEmailService> _emailServiceMock;
    private readonly Mock<ITokenService> _tokenServiceMock;
    private readonly ForgotPasswordCommandHandler _handler;

    public ForgotPasswordCommandHandlerTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);
        _context.Database.EnsureCreated();

        _emailServiceMock = new Mock<IEmailService>();
        _tokenServiceMock = new Mock<ITokenService>();

        _handler = new ForgotPasswordCommandHandler(_context, _emailServiceMock.Object, _tokenServiceMock.Object);
    }

    [Fact]
    public async Task Handle_WithValidEmail_GeneratesTokenStoresItAndSendsEmail()
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = "testuser",
            Email = "user@demo.com",
            PasswordHash = "hash",
            RowStatus = true,
            Status = true
        };
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        var command = new ForgotPasswordCommand("user@demo.com");

        // Act
        var token = await _handler.Handle(command, CancellationToken.None);

        // Assert
        token.Should().NotBeNullOrEmpty();
        token.Length.Should().Be(6); // 6-digit dynamic token

        // Verify token service was called to store the token
        _tokenServiceMock.Verify(x => x.StoreResetTokenAsync("user@demo.com", token, TimeSpan.FromMinutes(15)), Times.Once);

        // Verify email service was called to send the email
        _emailServiceMock.Verify(x => x.SendEmailAsync(
            "user@demo.com", 
            It.Is<string>(s => s.Contains("Password Reset")), 
            It.Is<string>(b => b.Contains(token))
        ), Times.Once);
    }

    [Fact]
    public async Task Handle_WithUnregisteredEmail_ThrowsArgumentException()
    {
        // Arrange
        var command = new ForgotPasswordCommand("unknown@demo.com");

        // Act
        Func<Task> action = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await action.Should().ThrowAsync<ArgumentException>()
            .WithMessage("No active account found with the provided email address.");
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}
