using Api;

namespace Api.Tests;

public class ScoringTests
{
    static readonly Ratings Perfect = new(5, 5, 5, 5, 5);

    [Fact]
    public void PerfectAnswerScoresFive() => Assert.Equal(5.0, Scoring.Score(Perfect));

    [Fact]
    public void HardFailIsCappedAtTwo() => Assert.Equal(2.0, Scoring.Score(Perfect with { HardFail = true }));

    [Fact]
    public void RatingOutOfRangeThrows() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Scoring.Score(Perfect with { Security = 6 }));

    [Fact]
    public void BetterAnswerWins() =>
        Assert.Equal("A", Scoring.Compare(new(Perfect, Perfect with { Correctness = 2 })).Winner);

    [Fact]
    public void EqualScoresAreDecidedByCorrectness() =>
        Assert.Equal("B", Scoring.Compare(new(Perfect with { Correctness = 4 }, Perfect with { Security = 3 })).Winner);
}

