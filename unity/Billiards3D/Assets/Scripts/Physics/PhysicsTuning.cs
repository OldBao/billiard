using UnityEngine;

public class PhysicsTuning : MonoBehaviour
{
    public PhysicsTuningConfig Config;

    private void FixedUpdate()
    {
        if (Config == null)
        {
            return;
        }

        var balls = FindObjectsOfType<Ball>();
        foreach (var ball in balls)
        {
            var rb = ball.GetComponent<Rigidbody>();
            if (rb == null)
            {
                continue;
            }

            rb.velocity = ApplyRollingFriction(rb.velocity, Config.RollingFriction, Time.fixedDeltaTime);
            if (rb.velocity.magnitude < Config.StopSpeed)
            {
                rb.velocity = Vector3.zero;
            }
        }
    }

    public static Vector3 ApplyRollingFriction(Vector3 velocity, float rollingFriction, float deltaTime)
    {
        var speed = velocity.magnitude;
        if (speed <= 0f)
        {
            return velocity;
        }

        var drop = rollingFriction * deltaTime;
        var newSpeed = Mathf.Max(0f, speed - drop);
        return velocity.normalized * newSpeed;
    }
}
