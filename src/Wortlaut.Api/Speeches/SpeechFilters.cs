namespace Wortlaut.Api.Speeches;

internal static class SpeechFilters
{
    public static List<object> Of(string? faction, string? speaker)
    {
        var filters = new List<object>();

        if (faction is not null)
        {
            filters.Add(new { term = TextQuery.Field("speaker.faction", faction) });
        }

        if (speaker is not null)
        {
            filters.Add(new { match_phrase = TextQuery.Field("speaker.name", speaker) });
        }

        return filters;
    }
}
