using UnityEngine;

public class Ball : MonoBehaviour
{
    private void OnEnable()
    {
        BallRegistry.Register(this);
    }

    private void OnDisable()
    {
        BallRegistry.Unregister(this);
    }
}
