using System;
using System.Threading;
using System.Threading.Tasks;
using AuthService.Application.Auth.Commands.Refresh;
using AuthService.Application.Common.Interfaces;
using AuthService.Application.DTOs;
using Moq;
using Xunit;
using FluentAssertions;

namespace AuthService.UnitTests.Commands;

public class RefreshTokenCommandHandlerTests
{
    private readonly Mock<ITokenService> _tokenServiceMock;
    private readonly RefreshTokenCommandHandler _handler;

    public RefreshTokenCommandHandlerTests()
    {
        _tokenServiceMock = new Mock<ITokenService>();
        _handler = new RefreshTokenCommandHandler(_tokenServiceMock.Object);
    }

    [Fact]
    public async Task Handle_CallsTokenServiceWithCorrectParameters()
    {
        // Arrange
        var command = new RefreshTokenCommand("access_token", "refresh_token", "pubkeyxml", "device1", "agent1");
        
        var expectedResponse = new AuthResponse
        {
            AccessToken = "new_access_token",
            RefreshToken = "new_refresh_token",
            ExpiresAt = DateTime.UtcNow.AddMinutes(15)
        };

        _tokenServiceMock.Setup(x => x.RefreshTokenAsync("access_token", "refresh_token", "pubkeyxml", "device1", "agent1"))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().BeEquivalentTo(expectedResponse);
        _tokenServiceMock.Verify(x => x.RefreshTokenAsync("access_token", "refresh_token", "pubkeyxml", "device1", "agent1"), Times.Once);
    }
}
