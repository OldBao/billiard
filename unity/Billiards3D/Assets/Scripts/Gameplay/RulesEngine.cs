public class RulesEngine
{
    private readonly RulesConfig _config;

    public RulesEngine(RulesConfig config)
    {
        _config = config;
    }

    public ShotResult EvaluateShot(ShotReport report)
    {
        var result = new ShotResult();

        var isFoul = report.IsScratch;
        if (!report.HitLegalBallFirst && report.HasObjectContact)
        {
            isFoul = true;
        }

        if (report.IsBreak && !IsLegalBreak(report))
        {
            isFoul = true;
        }

        result.IsFoul = isFoul;
        result.BallInHand = isFoul ? _config.BallInHandAfterFoul : BallInHandMode.None;
        result.ContinueTurn = !isFoul && report.PocketedOwnGroup;

        if (report.PocketedEightBall)
        {
            result.IsWin = !isFoul;
            result.SpotEightBall = isFoul && _config.SpotEightBallOnFoul;
        }

        return result;
    }

    private bool IsLegalBreak(ShotReport report)
    {
        if (_config.RequirePocketOnBreak && report.BallsPocketedCount > 0)
        {
            return true;
        }

        if (_config.RequireFourRailsOnBreak && report.RailsHitCount >= 4)
        {
            return true;
        }

        return !_config.RequireFourRailsOnBreak && !_config.RequirePocketOnBreak;
    }
}

public struct ShotReport
{
    public bool IsScratch;
    public bool HitLegalBallFirst;
    public bool HasObjectContact;
    public bool PocketedOwnGroup;
    public bool PocketedEightBall;
    public bool IsBreak;
    public int RailsHitCount;
    public int BallsPocketedCount;
}

public struct ShotResult
{
    public bool IsFoul;
    public BallInHandMode BallInHand;
    public bool ContinueTurn;
    public bool IsWin;
    public bool SpotEightBall;
}
