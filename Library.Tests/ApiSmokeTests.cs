using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Library.Tests;

public class ApiSmokeTests : IClassFixture<WebApplicationFactory<Library.Api.Program>>
{
    private readonly WebApplicationFactory<Library.Api.Program> _factory;
    public ApiSmokeTests(WebApplicationFactory<Library.Api.Program> factory) => _factory = factory;

    [Fact]
    public async Task GetBooks_ReturnsOk()
    {
        var client = _factory.CreateClient();
        var resp = await client.GetAsync("/api/Books");
        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
    }
}
