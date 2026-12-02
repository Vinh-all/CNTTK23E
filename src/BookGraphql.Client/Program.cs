using System.Net.Http.Json;
using System.Text.Json;

var baseUrl = args.Length > 0 ? args[0] : "http://localhost:5200";
using var http = new HttpClient { BaseAddress = new Uri(baseUrl) };

Console.WriteLine("=== BookGraphql Client ===");
Console.WriteLine($"API: {baseUrl}");

try
{
    var service = await http.GetFromJsonAsync<JsonElement>("/");
    Console.WriteLine("Service: " + service);

    const string compactQuery = """
        query {
          books {
            id
            title
          }
        }
        """;

    const string fullQuery = """
        query {
          books {
            id
            title
            author
            year
            genre
          }
        }
        """;

    const string invalidQuery = """
        query {
          books {
            id
            title
            price
          }
        }
        """;

    await SendQueryAsync(http, "Truy van rut gon - chi can id va title", compactQuery);
    await SendQueryAsync(http, "Truy van day du - ca 5 truong", fullQuery);
    await SendQueryAsync(http, "Truy van loi - truong price khong ho tro", invalidQuery);
}
catch (HttpRequestException ex)
{
    Console.WriteLine("Khong ket noi duoc may chu. Hay chay BookGraphql.Api truoc.");
    Console.WriteLine(ex.Message);
}

static async Task SendQueryAsync(HttpClient http, string title, string query)
{
    Console.WriteLine($"\n--- {title} ---");
    using var response = await http.PostAsJsonAsync("/graphql", new GraphqlRequest(query));
    var body = await response.Content.ReadFromJsonAsync<GraphqlResponse>();

    if (!response.IsSuccessStatusCode)
    {
        Console.WriteLine($"Loi {(int)response.StatusCode}: {string.Join("; ", body?.Errors ?? [])}");
        return;
    }

    Console.WriteLine(JsonSerializer.Serialize(body?.Data,
        new JsonSerializerOptions { WriteIndented = true }));
}

public sealed record GraphqlRequest(string Query);
public sealed record GraphqlResponse(JsonElement? Data, string[]? Errors);
