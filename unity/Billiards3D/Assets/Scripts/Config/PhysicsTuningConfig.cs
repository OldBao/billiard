using UnityEngine;

[CreateAssetMenu(menuName = "Billiards/Physics Tuning Config")]
public class PhysicsTuningConfig : ScriptableObject
{
    [Header("Friction")]
    public float RollingFriction = 0.02f;
    public float SlidingFriction = 0.06f;
    public float StopSpeed = 0.02f;

    [Header("Spin")]
    public float SpinDecay = 0.4f;
    public float SpinToVelocity = 0.02f;

    [Header("Cushions")]
    public float CushionRestitution = 0.92f;
    public float CushionSpinTransfer = 0.2f;

    [Header("Pockets")]
    public float PocketCaptureSpeed = 1.5f;
}
