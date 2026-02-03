using System.Collections.Generic;

public static class BallRegistry
{
    private static readonly HashSet<Ball> Balls = new HashSet<Ball>();

    public static int Count => Balls.Count;

    public static void Register(Ball ball)
    {
        if (ball == null)
        {
            return;
        }
        Balls.Add(ball);
    }

    public static void Unregister(Ball ball)
    {
        if (ball == null)
        {
            return;
        }
        Balls.Remove(ball);
    }

    public static void Clear()
    {
        Balls.Clear();
    }
}
