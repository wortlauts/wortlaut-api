namespace Wortlaut.Api.Speeches;

internal static class TextQuery
{
    private const string StemmedField = "text";
    private const string ExactField = "text.exact";
    private const string HtmlEncoder = "html";

    public static object Build(string? query, SearchMode mode)
    {
        if (query is null)
        {
            return new { match_all = new { } };
        }

        return mode switch
        {
            SearchMode.Phrase => new { match_phrase = Field(ExactField, query) },
            SearchMode.Fuzzy => new { match = Field(ExactField, new { query, fuzziness = "AUTO", @operator = "and" }) },
            _ => new { match = Field(StemmedField, new { query, @operator = "and" }) },
        };
    }

    public static object Highlight(SearchMode mode, object fieldOptions) => new
    {
        encoder = HtmlEncoder,
        pre_tags = new[] { "<mark>" },
        post_tags = new[] { "</mark>" },
        fields = Field(mode == SearchMode.Stem ? StemmedField : ExactField, fieldOptions),
    };

    public static object LeadingExcerpt(int size) => new
    {
        encoder = HtmlEncoder,
        fields = Field(StemmedField, new { no_match_size = size }),
    };

    public static Dictionary<string, object> Field(string name, object value) => new() { [name] = value };
}
