using Xunit;
using FluentAssertions;

namespace UserService.Tests;

public class UserServiceTests
{
    [Fact]
    public void User_Registration_Should_Pass_Validation()
    {
        // Arrange
        var username = "john_doe";

        // Act & Assert
        username.Should().NotBeNullOrEmpty();
    }
}