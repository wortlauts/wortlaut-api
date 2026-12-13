using System.Net;

namespace Wortlaut.Api.Tests.Integration;

[Collection(ApiCollection.Name)]
[Trait("Category", "Integration")]
public class SpeechEndpointTests(ApiFixture api)
{
    [Fact]
    public async Task Speech_IsReturnedWithTextReactionsSourceAndRights()
    {
        var response = await ApiResponse.GetAsync(api.Api, $"/v1/speeches/{SpeechSeed.AnnaMusterId}");

        Assert.Equal(HttpStatusCode.OK, response.Status);
        var speech = response.Body;
        Assert.Equal("Dr. Anna Muster", speech.GetProperty("speaker").GetProperty("name").GetString());
        Assert.Contains("soziale Marktwirtschaft", speech.GetProperty("text").GetString());
        Assert.Equal(2, speech.GetProperty("reactions").GetArrayLength());
        Assert.Equal("heckle", speech.GetProperty("reactions")[1].GetProperty("type").GetString());
        Assert.Equal("https://dserver.bundestag.de/btp/21/21010.pdf", speech.GetProperty("source_url").GetString());
        Assert.Equal("Deutscher Bundestag", speech.GetProperty("rights").GetProperty("attribution").GetString());
        Assert.Equal(["read", "quote"], speech.GetProperty("rights").GetProperty("allowed_actions").EnumerateArray().Select(action => action.GetString()));
    }

    [Fact]
    public async Task InternalFields_AreNotExposed()
    {
        var response = await ApiResponse.GetAsync(api.Api, $"/v1/speeches/{SpeechSeed.AnnaMusterId}");

        Assert.False(response.Body.TryGetProperty("content_hash", out _));
    }

    [Fact]
    public async Task SearchTerm_IsMarkedInTheFullText()
    {
        var response = await GetSpeech("?q=Digitalisierung");

        var highlighted = response.Body.GetProperty("highlighted_text").GetString();
        Assert.Contains("<mark>Digitalisierung</mark>", highlighted);
        Assert.Contains("soziale Marktwirtschaft", highlighted);
    }

    [Fact]
    public async Task SearchTerm_IsMarkedInItsInflectedForms()
    {
        var response = await GetSpeech("?q=Verwaltung");

        Assert.Contains("<mark>Verwaltungen</mark>", response.Body.GetProperty("highlighted_text").GetString());
    }

    [Fact]
    public async Task PhraseMode_MarksThePhraseAsOnePassage()
    {
        var response = await GetSpeech("?q=soziale%20Marktwirtschaft&mode=phrase");

        Assert.Contains("<mark>soziale Marktwirtschaft</mark>", response.Body.GetProperty("highlighted_text").GetString());
    }

    [Fact]
    public async Task PhraseMode_DoesNotMarkInflectedForms()
    {
        var response = await GetSpeech("?q=Verwaltung&mode=phrase");

        Assert.False(response.Body.TryGetProperty("highlighted_text", out _));
    }

    [Fact]
    public async Task FuzzyMode_MarksAMisspelledTerm()
    {
        var response = await GetSpeech("?q=Digitalisierun&mode=fuzzy");

        Assert.Contains("<mark>Digitalisierung</mark>", response.Body.GetProperty("highlighted_text").GetString());
    }

    [Theory]
    [InlineData("")]
    [InlineData("?q=Atomkraft")]
    public async Task SpeechWithoutAMatch_HasNoHighlightedText(string query)
    {
        var response = await GetSpeech(query);

        Assert.Equal(HttpStatusCode.OK, response.Status);
        Assert.False(response.Body.TryGetProperty("highlighted_text", out _));
        Assert.Equal("Dr. Anna Muster", response.Body.GetProperty("speaker").GetProperty("name").GetString());
    }

    [Fact]
    public async Task UnknownSearchMode_IsAValidationProblem()
    {
        var response = await GetSpeech("?q=Wort&mode=nope");

        Assert.Equal(HttpStatusCode.BadRequest, response.Status);
        Assert.True(response.Body.GetProperty("errors").TryGetProperty("mode", out _));
    }

    [Fact]
    public async Task UnknownSpeechWithASearchTerm_IsNotFound()
    {
        var response = await ApiResponse.GetAsync(api.Api, "/v1/speeches/99-99-99999?q=Wort");

        Assert.Equal(HttpStatusCode.NotFound, response.Status);
    }

    private Task<ApiResponse> GetSpeech(string query) =>
        ApiResponse.GetAsync(api.Api, $"/v1/speeches/{SpeechSeed.AnnaMusterId}{query}");

    [Fact]
    public async Task UnknownSpeech_IsAnsweredWithAProblemDetail()
    {
        var response = await ApiResponse.GetAsync(api.Api, "/v1/speeches/99-99-99999");

        Assert.Equal(HttpStatusCode.NotFound, response.Status);
        Assert.Equal("Speech not found", response.Body.GetProperty("title").GetString());
    }
}
