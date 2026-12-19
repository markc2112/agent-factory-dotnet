using Microsoft.AspNetCore.Mvc.Testing;
using Reqnroll;

namespace App.Specs.Steps;

[Binding]
public sealed class HttpSteps : IDisposable
{
    private readonly WebApplicationFactory<Program> _factory = new();
    private HttpResponseMessage? _response;

    [When("I call GET {word}")]
    public async Task WhenICallGet(string path)
    {
        _response = await _factory.CreateClient().GetAsync(path);
    }

    [Then("the response status is {int}")]
    public void ThenTheResponseStatusIs(int expected)
    {
        Assert.NotNull(_response);
        Assert.Equal(expected, (int)_response.StatusCode);
    }

    public void Dispose() => _factory.Dispose();
}
