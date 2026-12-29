namespace Api;

public record Ratings(int Correctness, int Security, int Readability, int Efficiency, int Instructions, bool HardFail = false);
public record Comparison(Ratings A, Ratings B);
public record Result(double ScoreA, double ScoreB, string Winner);

public static class Scoring
{
    public static double Score(Ratings r)
    {
        int[] values = [r.Correctness, r.Security, r.Readability, r.Efficiency, r.Instructions];
        if (values.Any(v => v is < 1 or > 5))
            throw new ArgumentOutOfRangeException(nameof(r), "Ratings must be from 1 to 5.");

        // Weights: 40, 20, 15, 15, 10 percent
        var total = (r.Correctness * 40 + r.Security * 20 + r.Readability * 15
                     + r.Efficiency * 15 + r.Instructions * 10) / 100.0;
        return r.HardFail ? Math.Min(total, 2.0) : total;
    }

    public static Result Compare(Comparison c)
    {
        double a = Score(c.A), b = Score(c.B);
        // Tie-break: correctness, then security, then readability
        var order = (a, c.A.Correctness, c.A.Security, c.A.Readability)
            .CompareTo((b, c.B.Correctness, c.B.Security, c.B.Readability));
        return new(a, b, order > 0 ? "A" : order < 0 ? "B" : "Tie");
    }
}
