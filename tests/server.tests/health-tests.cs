using System.Net;
using server.tests.support;
using Xunit;

public sealed class HealthTests
{
    [Fact]
    public async Task Health_ReturnsOk()
    {
        // Arrange
        using var factory = new ServerFactory();

        using var client = factory.CreateClient();

        // Act
        var response = await client.GetAsync("/health");

        // Assert
        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);
    }
}
