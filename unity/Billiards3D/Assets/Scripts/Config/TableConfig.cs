using UnityEngine;

[CreateAssetMenu(menuName = "Billiards/Table Config")]
public class TableConfig : ScriptableObject
{
    [Header("Ball")]
    public float BallRadius = 0.0285f;
    public float BallMass = 0.17f;

    [Header("Table")]
    public float TableLength = 2.54f;
    public float TableWidth = 1.27f;
    public float CushionRestitution = 0.92f;

    [Header("Pockets")]
    public float PocketRadius = 0.065f;
    public float PocketFunnelDepth = 0.02f;
}
