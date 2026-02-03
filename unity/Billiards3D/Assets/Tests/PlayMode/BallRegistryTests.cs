using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class BallRegistryTests
{
    [UnityTest]
    public IEnumerator Ball_Registers_OnEnable()
    {
        var go = new GameObject("Ball");
        go.AddComponent<Ball>();
        yield return null;
        Assert.AreEqual(1, BallRegistry.Count);
        Object.Destroy(go);
    }
}
