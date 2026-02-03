using System;
using UnityEngine;

public class PocketSensor : MonoBehaviour
{
    public event Action<Ball> BallPocketed;

    private void OnTriggerEnter(Collider other)
    {
        var ball = other.GetComponent<Ball>();
        if (ball == null)
        {
            return;
        }

        BallPocketed?.Invoke(ball);
    }
}
