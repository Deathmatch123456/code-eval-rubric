using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Npgsql;

public record Credentials(string? Email, string? Password);

public static class Auth
{
    public static void AddAuth(this WebApplicationBuilder builder)
    {
        builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie();
        builder.Services.AddAuthorization();
    }

    public static void MapAuth(this WebApplication app, NpgsqlDataSource db)
    {
        using (var create = db.CreateCommand("CREATE TABLE IF NOT EXISTS users (id serial PRIMARY KEY, email text NOT NULL UNIQUE, password_hash text NOT NULL)"))
            create.ExecuteNonQuery();

        var hasher = new PasswordHasher<string>();

        app.MapPost("/signup", async (Credentials c) =>
        {
            var email = c.Email?.Trim().ToLowerInvariant();
            if (email is null || !email.Contains('@') || c.Password is null || c.Password.Length < 8)
                return Results.BadRequest("Enter an email and a password of at least 8 characters.");

            await using var add = db.CreateCommand("INSERT INTO users (email, password_hash) VALUES ($1, $2) ON CONFLICT (email) DO NOTHING");
            add.Parameters.AddWithValue(email);
            add.Parameters.AddWithValue(hasher.HashPassword(email, c.Password));
            return await add.ExecuteNonQueryAsync() == 1
                ? Results.Ok("Account created.")
                : Results.Conflict("That email is already registered.");
        });

        app.MapPost("/login", async (Credentials c) =>
        {
            var email = c.Email?.Trim().ToLowerInvariant();
            if (email is null || c.Password is null) return Results.Unauthorized();

            await using var find = db.CreateCommand("SELECT password_hash FROM users WHERE email = $1");
            find.Parameters.AddWithValue(email);
            if (await find.ExecuteScalarAsync() is not string hash ||
                hasher.VerifyHashedPassword(email, hash, c.Password) == PasswordVerificationResult.Failed)
                return Results.Unauthorized();

            var identity = new ClaimsIdentity([new Claim(ClaimTypes.Name, email)], CookieAuthenticationDefaults.AuthenticationScheme);
            return Results.SignIn(new ClaimsPrincipal(identity), authenticationScheme: CookieAuthenticationDefaults.AuthenticationScheme);
        });

        app.MapPost("/logout", () => Results.SignOut(authenticationSchemes: [CookieAuthenticationDefaults.AuthenticationScheme]));
        app.MapGet("/me", (ClaimsPrincipal user) => Results.Ok(user.Identity!.Name)).RequireAuthorization();
    }
}

