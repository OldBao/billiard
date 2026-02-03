using NUnit.Framework;

public class ScoreCalculatorTests
{
    [Test]
    public void Score_Decreases_With_Strokes_And_Time()
    {
        var score = ScoreCalculator.Calculate(1000, 3, 20, 1, 50, 2, 100);
        Assert.AreEqual(1000 - (3 * 50) - (20 * 2) - (1 * 100), score);
    }
}
