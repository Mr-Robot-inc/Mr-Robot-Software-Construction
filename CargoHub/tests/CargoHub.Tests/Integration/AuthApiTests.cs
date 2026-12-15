using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using CargoHub.Api.Dtos;

namespace CargoHub.Tests.Integration;

public class AuthApiTests : IClassFixture<CargohubApiFactory>
{
    private readonly CargohubApiFactory _factory;

    public AuthApiTests(CargohubApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetClients_WithoutToken_Returns401()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/clients");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetClients_WithToken_Returns200()
    {
        var client = _factory.CreateAuthenticatedClient();

        var response = await client.GetAsync("/api/clients");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetClients_WithTamperedToken_Returns401()
    {
        var client = _factory.CreateAuthenticatedClient();
        var token = client.DefaultRequestHeaders.Authorization!.Parameter!;
        var tampered = token[..^1] + (token[^1] == 'a' ? 'b' : 'a');
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tampered);

        var response = await client.GetAsync("/api/clients");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Login_WrongPassword_Returns401()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/login",
            new LoginUserDto { Username = "admin", Password = "wrong-password" });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Register_AsMember_Returns403()
    {
        var client = _factory.CreateAuthenticatedClient("analytics");

        var response = await client.PostAsJsonAsync("/api/auth/register",
            new RegisterUserDto { Username = "newperson", Password = "longenough1" });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}