using UnityEngine;

[CreateAssetMenu(menuName = "Billiards/Rules Config")]
public class RulesConfig : ScriptableObject
{
    [Header("Break")]
    public bool RequireFourRailsOnBreak = true;
    public bool RequirePocketOnBreak = false;

    [Header("Fouls")]
    public bool NoCallShots = true;
    public bool SpotEightBallOnFoul = true;

    [Header("Ball In Hand")]
    public BallInHandMode BallInHandAfterFoul = BallInHandMode.HeadStringOnly;
}

public enum BallInHandMode
{
    None = 0,
    HeadStringOnly = 1,
    Anywhere = 2
}
