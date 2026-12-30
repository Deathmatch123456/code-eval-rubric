using System.Diagnostics;
using System.Text;
using System.Text.Json;

public record Submission(string? Code);

public static class CodeCheck
{
    public static void MapCheck(this WebApplication app)
    {
        var script = Path.Combine(app.Environment.ContentRootPath, "checker", "checker.py");

        app.MapPost("/check", async (Submission s) =>
        {
            if (string.IsNullOrWhiteSpace(s.Code) || s.Code.Length > 20000)
                return Results.BadRequest("Paste between 1 and 20,000 characters of Python.");

            var start = new ProcessStartInfo(OperatingSystem.IsWindows() ? "python" : "python3")
            {
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                StandardInputEncoding = new UTF8Encoding(false)
            };
            start.ArgumentList.Add(script);

            using var process = Process.Start(start)!;
            using var limit = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            try
            {
                var output = process.StandardOutput.ReadToEndAsync(limit.Token);
                await process.StandardInput.WriteAsync(s.Code.AsMemory(), limit.Token);
                process.StandardInput.Close();
                await process.WaitForExitAsync(limit.Token);
                if (process.ExitCode != 0) return Results.Problem("Could not check that code.");
                return Results.Ok(JsonSerializer.Deserialize<string[]>(await output));
            }
            catch (OperationCanceledException)
            {
                process.Kill();
                return Results.Problem("The check took too long.");
            }
        }).RequireAuthorization();
    }
}
