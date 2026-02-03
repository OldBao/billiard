using NUnit.Framework;
using UnityEngine;

public class PhysicsTuningTests
{
    [Test]
    public void ApplyRollingFriction_ReducesSpeed()
    {
        var v = new Vector3(1f, 0f, 0f);
        var v2 = PhysicsTuning.ApplyRollingFriction(v, 0.5f, 1f);
        Assert.Less(v2.magnitude, v.magnitude);
    }
}
