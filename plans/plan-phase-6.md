# phase-6
## step-17
```bash
for module in auth rooms gameplay history; do
    dotnet new xunit \
        -o tests/${module}.tests \
        -f net10.0

    dotnet add \
        tests/${module}.tests/${module}.tests.csproj \
        reference \
        src/modules/${module}/${module}.csproj
done
```

```bash
find tests -name '*.csproj' \
    -exec dotnet sln draw-and-guess.sln add {} \;
```

```bash 
dotnet new xunit \
    -o tests/server.tests \
    -f net10.0

dotnet add tests/server.tests reference \
    src/server/server.csproj

dotnet add tests/server.tests package \
    Microsoft.AspNetCore.Mvc.Testing \
    --version '10.0.*'

dotnet sln add tests/server.tests/server.tests.csproj
```

## step-18
```bash
cat > "tests/server.tests/health-tests.cs" <<EOF
using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

public sealed class HealthTests
{
    [Fact]
    public async Task Health_ReturnsOk()
    {
        // Arrange
        using var factory =
            new WebApplicationFactory<Program>();

        using var client = factory.CreateClient();

        // Act
        var response = await client.GetAsync("/health");

        // Assert
        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);
    }
}
EOF
```

```bash
find tests -name 'UnitTest1.cs' -delete

dotnet test
```
