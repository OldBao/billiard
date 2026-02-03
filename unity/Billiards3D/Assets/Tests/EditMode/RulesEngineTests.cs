using NUnit.Framework;
using UnityEngine;

public class RulesEngineTests
{
    [Test]
    public void Scratch_Grants_HeadStringBallInHand()
    {
        var config = ScriptableObject.CreateInstance<RulesConfig>();
        var rules = new RulesEngine(config);
        var result = rules.EvaluateShot(new ShotReport { IsScratch = true });
        Assert.AreEqual(BallInHandMode.HeadStringOnly, result.BallInHand);
        Assert.IsTrue(result.IsFoul);
    }
}
