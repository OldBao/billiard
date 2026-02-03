using NUnit.Framework;
using UnityEngine;

public class ConfigTests
{
    [Test]
    public void TableConfig_Has_Defaults()
    {
        var cfg = ScriptableObject.CreateInstance<TableConfig>();
        Assert.Greater(cfg.BallRadius, 0f);
        Assert.Greater(cfg.TableLength, 0f);
    }
}
