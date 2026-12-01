using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var connectionString = builder.Configuration["CONNECTION_STRING"]
    ?? "Host=localhost;Port=5432;Database=app;Username=postgres;Password=1234";

var db = NpgsqlDataSource.Create(connectionString);

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();
await using (var cmd = db.CreateCommand(
    "CREATE TABLE IF NOT EXISTS notes (" +
    "id SERIAL PRIMARY KEY, " +
    "title TEXT NOT NULL, " +
    "text TEXT NOT NULL)"))
{
    await cmd.ExecuteNonQueryAsync();
}
app.Logger.LogInformation("Connected to PostgreSQL, table notes is ready");

app.MapGet("/", () => "NoteService is running. Try /health or /notes");
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.MapGet("/notes", async () =>
{
    var notes = new List<Note>();
    await using var cmd = db.CreateCommand("SELECT id, title, text FROM notes ORDER BY id");
    await using var reader = await cmd.ExecuteReaderAsync();
    while (await reader.ReadAsync())
    {
        notes.Add(new Note(reader.GetInt32(0), reader.GetString(1), reader.GetString(2)));
    }
    return Results.Ok(notes);
});

app.MapGet("/notes/{id:int}", async (int id) =>
{
    await using var cmd = db.CreateCommand("SELECT id, title, text FROM notes WHERE id = @id");
    cmd.Parameters.AddWithValue("id", id);
    await using var reader = await cmd.ExecuteReaderAsync();
    if (!await reader.ReadAsync()) return Results.NotFound();
    return Results.Ok(new Note(reader.GetInt32(0), reader.GetString(1), reader.GetString(2)));
});

app.MapPost("/notes", async (NoteInput input) =>
{
    await using var cmd = db.CreateCommand("INSERT INTO notes (title, text) VALUES (@title, @text) RETURNING id");
    cmd.Parameters.AddWithValue("title", input.Title);
    cmd.Parameters.AddWithValue("text", input.Text);
    var id = (int)(await cmd.ExecuteScalarAsync())!;
    return Results.Created($"/notes/{id}", new Note(id, input.Title, input.Text));
});

app.MapPut("/notes/{id:int}", async (int id, NoteInput input) =>
{
    await using var cmd = db.CreateCommand("UPDATE notes SET title = @title, text = @text WHERE id = @id");
    cmd.Parameters.AddWithValue("id", id);
    cmd.Parameters.AddWithValue("title", input.Title);
    cmd.Parameters.AddWithValue("text", input.Text);
    var rows = await cmd.ExecuteNonQueryAsync();
    if (rows == 0) return Results.NotFound();
    return Results.Ok(new Note(id, input.Title, input.Text));
});

app.MapDelete("/notes/{id:int}", async (int id) =>
{
    await using var cmd = db.CreateCommand("DELETE FROM notes WHERE id = @id");
    cmd.Parameters.AddWithValue("id", id);
    var rows = await cmd.ExecuteNonQueryAsync();
    if (rows == 0) return Results.NotFound();
    return Results.NoContent();
});

app.Run("http://0.0.0.0:8081"); // ВАЖНО: слушаем порт 8081

record Note(int Id, string Title, string Text);
record NoteInput(string Title, string Text);