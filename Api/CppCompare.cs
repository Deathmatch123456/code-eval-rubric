using System.Diagnostics;

namespace Api;

public record CppRequest(string? A, string? B);

public static class CppCompare
{
    // One comparison at a time, to protect the server's memory
    static readonly SemaphoreSlim Gate = new(1, 1);

    public static void MapCppCompare(this WebApplication app)
    {
        app.MapPost("/compare-files", async (CppRequest r) =>
        {
            if (r.A is null || r.B is null) return Results.BadRequest("Both A and B are required.");
            if (r.A.Length > 100_000 || r.B.Length > 100_000) return Results.BadRequest("Each input must be under 100,000 characters.");

            var tool = Path.Combine(AppContext.BaseDirectory, "compare-tool");
            if (!File.Exists(tool)) return Results.Problem("Compare tool is not installed.", statusCode: 503);

            await Gate.WaitAsync();
            var dir = Directory.CreateTempSubdirectory();
            try
            {
                var a = Path.Combine(dir.FullName, "a.txt");
                var b = Path.Combine(dir.FullName, "b.txt");
                await File.WriteAllTextAsync(a, r.A);
                await File.WriteAllTextAsync(b, r.B);

                var info = new ProcessStartInfo(tool) { RedirectStandardOutput = true };
                info.ArgumentList.Add(a);
                info.ArgumentList.Add(b);

                using var process = Process.Start(info)!;
                using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
                try
                {
                    var output = await process.StandardOutput.ReadToEndAsync(timeout.Token);
                    await process.WaitForExitAsync(timeout.Token);
                    return process.ExitCode == 0
                        ? Results.Ok(new { output })
                        : Results.BadRequest("Could not compare. Limit is 5000 lines each.");
                }
                catch (OperationCanceledException)
                {
                    process.Kill();
                    return Results.Problem("Comparison took too long.", statusCode: 504);
                }
            }
            finally
            {
                dir.Delete(true);
                Gate.Release();
            }
        }).RequireAuthorization();
    }
}
