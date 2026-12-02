using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://localhost:5200");
var app = builder.Build();

// 5 cuon sach trong bo nho; hai ban ghi dau theo vi du trong tai lieu.
var books = new List<Book>
{
    new(1, "C# in Depth", "Jon Skeet", 2019, "Programming"),
    new(2, "Designing Data-Intensive Applications", "Martin Kleppmann", 2017, "Architecture"),
    new(3, "Learning Web Design", "Jennifer Niederst Robbins", 2018, "Web"),
    new(4, "HTML and CSS: Design and Build Websites", "Jon Duckett", 2011, "Web"),
    new(5, "ASP.NET Core in Action", "Andrew Lock", 2023, "Web")
};

app.MapGet("/", () => Results.Ok(new
{
    service = "BookGraphqlApi",
    graphqlEndpoint = "/graphql"
}));

app.MapPost("/graphql", (GraphqlRequest? request) =>
{
    var response = ExecuteQuery(request?.Query, books);
    return response.HasErrors
        ? Results.BadRequest(response)
        : Results.Ok(response);
});

app.Run();

static GraphqlResponse ExecuteQuery(string? query, List<Book> books)
{
    // Nac 1: truy van rong?
    if (string.IsNullOrWhiteSpace(query))
        return GraphqlResponse.FromError("Truy van GraphQL khong duoc rong.");

    // Nac 2: co dung dang books { ... } va co truong?
    var requestedFields = ParseBookFields(query);
    if (requestedFields.Count == 0)
        return GraphqlResponse.FromError(
            "Truy van can co dang: query { books { id title } }.");

    // Nac 3: truong co trong luoc do thu gon?
    var supportedFields = new HashSet<string>(StringComparer.Ordinal)
        { "id", "title", "author", "year", "genre" };

    var unsupported = requestedFields
        .Where(field => !supportedFields.Contains(field))
        .ToArray();

    if (unsupported.Length > 0)
        return GraphqlResponse.FromError(
            $"Truong khong ho tro: {string.Join(", ", unsupported)}. Cac truong ho tro: id, title, author, year, genre");

    // Nac 4: dinh hinh JSON theo dung truong duoc yeu cau.
    var shaped = books.Select(book => ShapeBook(book, requestedFields)).ToArray();
    return GraphqlResponse.FromData(new Dictionary<string, object?>
    {
        ["books"] = shaped
    });
}

static List<string> ParseBookFields(string query)
{
    var normalized = System.Text.RegularExpressions.Regex.Replace(query, @"\s+", " ");
    var match = System.Text.RegularExpressions.Regex.Match(
        normalized,
        @"books\s*\{\s*(?<fields>[A-Za-z\s]+?)\s*\}",
        System.Text.RegularExpressions.RegexOptions.IgnoreCase);

    if (!match.Success)
        return [];

    return match.Groups["fields"].Value
        .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
        .Distinct(StringComparer.Ordinal)
        .ToList();
}

static Dictionary<string, object?> ShapeBook(Book book, List<string> fields)
{
    var shaped = new Dictionary<string, object?>();
    foreach (var field in fields)
    {
        shaped[field] = field switch
        {
            "id" => book.Id,
            "title" => book.Title,
            "author" => book.Author,
            "year" => book.Year,
            "genre" => book.Genre,
            _ => null
        };
    }
    return shaped;
}

public sealed record Book(int Id, string Title, string Author, int Year, string Genre);
public sealed record GraphqlRequest([property: JsonPropertyName("query")] string? Query);

public sealed record GraphqlResponse(
    [property: JsonPropertyName("data")] Dictionary<string, object?>? Data,
    [property: JsonPropertyName("errors")] string[]? Errors)
{
    [JsonIgnore]
    public bool HasErrors => Errors is { Length: > 0 };

    public static GraphqlResponse FromData(Dictionary<string, object?> data)
        => new(data, null);

    public static GraphqlResponse FromError(string message)
        => new(null, [message]);
}
