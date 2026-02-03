using UnityEngine;

public class TurnManager : MonoBehaviour
{
    public RulesConfig RulesConfig;
    public bool IsPlayerOneTurn = true;

    private RulesEngine _rulesEngine;

    private void Awake()
    {
        if (RulesConfig == null)
        {
            RulesConfig = ScriptableObject.CreateInstance<RulesConfig>();
        }
        _rulesEngine = new RulesEngine(RulesConfig);
    }

    public ShotResult EndTurn(ShotReport report)
    {
        if (_rulesEngine == null)
        {
            _rulesEngine = new RulesEngine(RulesConfig);
        }

        var result = _rulesEngine.EvaluateShot(report);
        if (!result.ContinueTurn)
        {
            IsPlayerOneTurn = !IsPlayerOneTurn;
        }

        return result;
    }
}
