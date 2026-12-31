using Api;
using System.Text.Json;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);
var db = NpgsqlDataSource.Create(builder.Configuration.GetConnectionString("Db")!);

await using (var create = db.CreateCommand("CREATE TABLE IF NOT EXISTS comparisons (id serial PRIMARY KEY, created_at timestamptz NOT NULL DEFAULT now(), ratings text NOT NULL, result text NOT NULL)"))
    await create.ExecuteNonQueryAsync();

builder.AddAuth();
var app = builder.Build();

app.MapPost("/compare", async (Comparison c) =>
{
    if (c.A is null || c.B is null) return Results.BadRequest("Both A and B are required.");
    object result;
    try { result = Scoring.Compare(c); }
    catch (ArgumentOutOfRangeException) { return Results.BadRequest("Ratings must be from 1 to 5."); }

    await using var save = db.CreateCommand("INSERT INTO comparisons (ratings, result) VALUES ($1, $2)");
    save.Parameters.AddWithValue(JsonSerializer.Serialize(c));
    save.Parameters.AddWithValue(JsonSerializer.Serialize(result));
    await save.ExecuteNonQueryAsync();
    return Results.Ok(result);
}).RequireAuthorization();

app.MapAuth(db);
app.MapCheck();
app.MapCppCompare();
app.Run();





