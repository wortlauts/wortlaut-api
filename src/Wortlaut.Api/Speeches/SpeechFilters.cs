namespace Wortlaut.Api.Speeches;

internal static class SpeechFilters
{
    public static object Faction(string faction) => new { term = TextQuery.Field("speaker.faction", faction) };

    public static object Speaker(string speaker) => new { match_phrase = TextQuery.Field("speaker.name", speaker) };
}
