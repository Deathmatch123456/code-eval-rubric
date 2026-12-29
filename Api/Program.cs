using Api;

var app = WebApplication.CreateBuilder(args).Build();

app.MapPost("/compare", (Comparison c) =>
{
    if (c.A is null || c.B is null) return Results.BadRequest("Both A and B are required.");
    try { return Results.Ok(Scoring.Compare(c)); }
    catch (ArgumentOutOfRangeException) { return Results.BadRequest("Ratings must be from 1 to 5."); }
});

app.Run();
