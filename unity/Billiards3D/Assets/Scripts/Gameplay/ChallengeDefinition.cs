using UnityEngine;

public enum ChallengeObjectiveType
{
    SinkTarget = 0,
    SinkAll = 1,
    BankTarget = 2,
    Combo = 3,
    AvoidScratch = 4
}

[CreateAssetMenu(menuName = "Billiards/Challenge Definition")]
public class ChallengeDefinition : ScriptableObject
{
    public string ChallengeId = "challenge_001";
    public Vector3 CueBallPosition;
    public Vector3[] BallPositions;

    public ChallengeObjectiveType ObjectiveType = ChallengeObjectiveType.SinkTarget;
    public int TargetBallNumber = 1;

    public int ParStrokes = 3;
    public float TimeLimitSeconds = 0f;
}
