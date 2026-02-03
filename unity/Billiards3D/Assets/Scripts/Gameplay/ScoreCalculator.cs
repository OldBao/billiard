public static class ScoreCalculator
{
    public static int Calculate(
        int baseScore,
        int strokes,
        int seconds,
        int fouls,
        int strokePenalty,
        int timePenalty,
        int foulPenalty)
    {
        var score = baseScore - (strokes * strokePenalty) - (seconds * timePenalty) - (fouls * foulPenalty);
        return score;
    }
}
