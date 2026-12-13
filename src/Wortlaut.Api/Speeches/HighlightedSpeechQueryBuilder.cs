namespace Wortlaut.Api.Speeches;

internal static class HighlightedSpeechQueryBuilder
{
    private const int WholeFieldAsOneFragment = 0;

    public static Dictionary<string, object> Build(string id, string query, SearchMode mode) => new()
    {
        ["size"] = 1,
        ["query"] = new
        {
            @bool = new
            {
                filter = new { ids = new { values = new[] { id } } },
                should = new[] { TextQuery.Build(query, mode) },
            },
        },
        ["highlight"] = TextQuery.Highlight(mode, new { number_of_fragments = WholeFieldAsOneFragment }),
    };
}
