using Microsoft.AspNetCore.Identity;
using Npgsql;

public record Credentials(string? Email, string? Password);

public static class Auth
{
    public static void MapAuth(this WebApplication app, NpgsqlDataSource db)
    {
        using (var create = db.CreateCommand("CREATE TABLE IF NOT EXISTS users (id serial PRIMARY KEY, email text NOT NULL UNIQUE, password_hash text NOT NULL)"))
            create.ExecuteNonQuery();

        app.MapPost("/signup", async (Credentials c) =>
        {
            var email = c.Email?.Trim().ToLowerInvariant();
            if (email is null || !email.Contains('@') || c.Password is null || c.Password.Length < 8)
                return Results.BadRequest("Enter an email and a password of at least 8 characters.");

            var hash = new PasswordHasher<string>().HashPassword(email, c.Password);
            await using var add = db.CreateCommand("INSERT INTO users (email, password_hash) VALUES ($1, $2) ON CONFLICT (email) DO NOTHING");
            add.Parameters.AddWithValue(email);
            add.Parameters.AddWithValue(hash);
            return await add.ExecuteNonQueryAsync() == 1
                ? Results.Ok("Account created.")
                : Results.Conflict("That email is already registered.");
        });
    }
}
