using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools.Utils;

public class AimMathTests
{
    [Test]
    public void AngleToDirection_ZeroDegrees_IsForward()
    {
        var dir = AimMath.AngleToDirection(0f);
        Assert.That(dir, Is.EqualTo(Vector3.forward).Using(Vector3ComparerWithEqualsOperator.Instance));
    }
}
