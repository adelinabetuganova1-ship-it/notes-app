var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpClient();
var app = builder.Build();

app.MapGet("/", () => "StatsService is running. Try /stats");

app.MapGet("/stats", async (IHttpClientFactory httpClientFactory, IConfiguration config) =>
{
    var client = httpClientFactory.CreateClient();
    var noteServiceUrl = config["NOTE_SERVICE_URL"] ?? "http://localhost:8081"; 
    
    try 
    {
        // Идем в NoteService и получаем список заметок
        var notes = await client.GetFromJsonAsync<List<object>>($"{noteServiceUrl}/notes");
        var count = notes?.Count ?? 0;
        
        return Results.Ok(new 
        { 
            Service = "StatsService", 
            TotalNotes = count,
            Message = "Данные успешно получены из NoteService по HTTP" 
        });
    }
    catch (Exception ex)
    {
        return Results.Problem("Ошибка связи с NoteService: " + ex.Message);
    }
});

app.Run("http://0.0.0.0:8082"); // ВАЖНО: слушаем порт 8082