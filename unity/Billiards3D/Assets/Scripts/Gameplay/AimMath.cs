using UnityEngine;

public static class AimMath
{
    public static Vector3 AngleToDirection(float degrees)
    {
        var radians = degrees * Mathf.Deg2Rad;
        return new Vector3(Mathf.Sin(radians), 0f, Mathf.Cos(radians));
    }
}
