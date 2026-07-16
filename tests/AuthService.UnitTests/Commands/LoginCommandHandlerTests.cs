using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AuthService.Application.Auth.Commands.Login;
using AuthService.Application.Common.Interfaces;
using AuthService.Application.DTOs;
using AuthService.Domain.Entities;
using AuthService.Infrastructure.Persistence;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace AuthService.UnitTests.Commands;

public class LoginCommandHandlerTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly Mock<IPasswordHasher> _passwordHasherMock;
    private readonly Mock<ITokenService> _tokenServiceMock;
    private readonly LoginCommandHandler _handler;

    public LoginCommandHandlerTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);
        _context.Database.EnsureCreated();

        _passwordHasherMock = new Mock<IPasswordHasher>();
        _tokenServiceMock = new Mock<ITokenService>();

        _handler = new LoginCommandHandler(_context, _passwordHasherMock.Object, _tokenServiceMock.Object);
    }

    [Fact]
    public async Task Handle_WithValidCredentials_ReturnsAuthResponseAndSavesPublicKey()
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = "testuser",
            PasswordHash = "hashedpassword",
            Email = "test@demo.com",
            RowStatus = true,
            Status = true
        };
        _context.Users.Add(user);

        var role = new Role
        {
            Id = Guid.NewGuid(),
            Name = "User",
            RowStatus = true,
            Status = true
        };
        _context.Roles.Add(role);

        _context.UserRoles.Add(new UserRole
        {
            UserId = user.Id,
            RoleId = role.Id,
            RowStatus = true,
            Status = true
        });

        var menu = new Menu
        {
            Id = Guid.NewGuid(),
            Name = "Orders",
            Path = "/orders",
            RowStatus = true,
            Status = true
        };
        _context.Menus.Add(menu);

        _context.RoleMenuPermissions.Add(new RoleMenuPermission
        {
            RoleId = role.Id,
            MenuId = menu.Id,
            CanRead = true,
            CanCreate = false,
            CanUpdate = false,
            CanDelete = false,
            CanGivePermission = false,
            RowStatus = true,
            Status = true
        });

        await _context.SaveChangesAsync();

        _passwordHasherMock.Setup(x => x.VerifyPassword("password123", "hashedpassword")).Returns(true);

        var tokenResponse = new AuthResponse
        {
            AccessToken = "valid_access_token",
            RefreshToken = "valid_refresh_token",
            ExpiresAt = DateTime.UtcNow.AddMinutes(15)
        };

        _tokenServiceMock.Setup(x => x.GenerateTokens(
            It.IsAny<User>(),
            It.Is<List<string>>(r => r.Contains("User")),
            It.Is<List<string>>(p => p.Contains("Orders.Read")),
            "pubkeyxml",
            "device1",
            "agent1"
        )).Returns(tokenResponse);

        var command = new LoginCommand("testuser", "password123", "pubkeyxml", "device1", "agent1", "127.0.0.1");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result!.AccessToken.Should().Be("valid_access_token");
        result.RefreshToken.Should().Be("valid_refresh_token");

        // Verify public key record is saved for auditing
        var savedKey = await _context.UserPublicKeys.FirstOrDefaultAsync(k => k.UserId == user.Id);
        savedKey.Should().NotBeNull();
        savedKey!.PublicKeyXml.Should().Be("pubkeyxml");
        savedKey.DeviceId.Should().Be("device1");
        savedKey.UserAgent.Should().Be("agent1");
        savedKey.Token.Should().Be("valid_refresh_token");
    }

    [Fact]
    public async Task Handle_WithInvalidPassword_ReturnsNull()
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = "testuser",
            PasswordHash = "hashedpassword",
            Email = "test@demo.com",
            RowStatus = true,
            Status = true
        };
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        _passwordHasherMock.Setup(x => x.VerifyPassword("wrong_password", "hashedpassword")).Returns(false);

        var command = new LoginCommand("testuser", "wrong_password", "pubkeyxml", "device1", "agent1", "127.0.0.1");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task Handle_WithNonExistentUser_ReturnsNull()
    {
        // Arrange
        var command = new LoginCommand("nonexistent", "password123", "pubkeyxml", "device1", "agent1", "127.0.0.1");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().BeNull();
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}
