using Microsoft.AspNetCore.Mvc;
using Wortlaut.Api.Http;

namespace Wortlaut.Api.Speeches;

internal static class SpeechEndpoints
{
    public static void MapSpeechEndpoints(this RouteGroupBuilder api)
    {
        var speeches = api.MapGroup("/speeches").WithTags("Speeches");

        speeches.MapGet("/search", async ([AsParameters] SearchParameters parameters, SpeechService service, CancellationToken cancellationToken) =>
            parameters.TryCreateRequest(out var request, out var errors)
                ? Results.Ok(await service.SearchAsync(request, cancellationToken))
                : Results.ValidationProblem(errors))
            .WithName("SearchSpeeches")
            .WithSummary("Search speeches by word or phrase, with filters, highlights and facet counts")
            .Produces<SearchResponse>()
            .ProducesValidationProblem();

        speeches.MapGet("/{id}", GetSpeechAsync)
            .WithName("GetSpeech")
            .WithSummary("Get one speech with its full text, reactions and source, optionally with a search term marked")
            .Produces<SpeechDetail>()
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound);
    }

    private static async Task<IResult> GetSpeechAsync(
        string id,
        [FromQuery(Name = "q")] string? query,
        [FromQuery(Name = "mode")] string? mode,
        SpeechService service,
        CancellationToken cancellationToken)
    {
        var errors = new ParameterErrors();
        var searchMode = errors.ParseEnum("mode", mode, SearchMode.Stem);
        if (errors.Any)
        {
            return Results.ValidationProblem(errors.ToDictionary());
        }

        var speech = string.IsNullOrWhiteSpace(query)
            ? await service.FindAsync(id, cancellationToken)
            : await service.FindHighlightedAsync(id, query.Trim(), searchMode, cancellationToken);
        return speech is null
            ? Results.Problem(statusCode: StatusCodes.Status404NotFound, title: "Speech not found")
            : Results.Ok(speech);
    }
}
