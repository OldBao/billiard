public class ChallengeEvaluator
{
    public bool IsComplete(ChallengeDefinition def, ChallengeProgress progress)
    {
        switch (def.ObjectiveType)
        {
            case ChallengeObjectiveType.SinkTarget:
            case ChallengeObjectiveType.BankTarget:
            case ChallengeObjectiveType.Combo:
                return progress.TargetBallPocketed;
            case ChallengeObjectiveType.SinkAll:
                return progress.AllTargetsPocketed;
            case ChallengeObjectiveType.AvoidScratch:
                return progress.TargetBallPocketed && !progress.Scratched;
            default:
                return false;
        }
    }
}

public struct ChallengeProgress
{
    public bool TargetBallPocketed;
    public bool AllTargetsPocketed;
    public bool Scratched;
}
