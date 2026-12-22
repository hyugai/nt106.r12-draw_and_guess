using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace server.tests;

public sealed class SitePagesTests
{
    [Theory]
    [InlineData("/", "href=\"/privacy\"")]
    [InlineData("/privacy", "Privacy policy")]
    public async Task PublicPages_AreServedAsHtmlWithoutSignIn(string path, string expected)
    {
        await using var factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder => builder.UseEnvironment("Development"));
        using var client = factory.CreateClient();

        using var response = await client.GetAsync(path);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/html", response.Content.Headers.ContentType?.MediaType);
        Assert.Contains(expected, await response.Content.ReadAsStringAsync());
    }
}
