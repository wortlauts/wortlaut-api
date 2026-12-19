using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Mvc;
using Wortlaut.Api.Http;
using Wortlaut.Api.Speeches;

namespace Wortlaut.Api.Trends;

public sealed record TrendParameters(
    [FromQuery(Name = "q")] string? Query,
    [FromQuery(Name = "mode")] string? Mode,
    [FromQuery(Name = "bucket")] string? Bucket,
    [FromQuery(Name = "normalize")] bool? Normalize,
    [FromQuery(Name = "faction")] string? Faction,
    [FromQuery(Name = "speaker")] string? Speaker)
{
    public bool TryCreateRequest(
        [NotNullWhen(true)] out TrendRequest? request,
        out IDictionary<string, string[]> errors)
    {
        var parameterErrors = new ParameterErrors();

        var mode = parameterErrors.ParseEnum("mode", Mode, SearchMode.Stem);
        var bucket = parameterErrors.ParseEnum("bucket", Bucket, TrendBucket.Year);

        errors = parameterErrors.ToDictionary();
        request = parameterErrors.Any
            ? null
            : new TrendRequest(NullIfBlank(Query), mode, bucket, Normalize ?? false, NullIfBlank(Faction), NullIfBlank(Speaker));
        return request is not null;
    }

    private static string? NullIfBlank(string? text) => string.IsNullOrWhiteSpace(text) ? null : text.Trim();
}
