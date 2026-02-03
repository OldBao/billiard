using UnityEngine;

public class ShotController : MonoBehaviour
{
    [Header("References")]
    public Rigidbody CueBall;

    [Header("Aim")]
    public float AimDegrees;
    public float AimSpeed = 90f;

    [Header("Power")]
    public float MinPower = 0f;
    public float MaxPower = 20f;
    public float PowerStep = 0.5f;
    public float CurrentPower = 6f;

    public bool CanShoot = true;

    private void Update()
    {
        if (!CanShoot || CueBall == null)
        {
            return;
        }

        var aimInput = 0f;
        if (Input.GetKey(KeyCode.A))
        {
            aimInput -= 1f;
        }
        if (Input.GetKey(KeyCode.D))
        {
            aimInput += 1f;
        }
        AimDegrees += aimInput * AimSpeed * Time.deltaTime;

        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            CurrentPower = Mathf.Max(MinPower, CurrentPower - PowerStep);
        }
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            CurrentPower = Mathf.Min(MaxPower, CurrentPower + PowerStep);
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Shoot();
        }
    }

    public void Shoot()
    {
        if (CueBall == null)
        {
            return;
        }

        var dir = AimMath.AngleToDirection(AimDegrees).normalized;
        CueBall.AddForce(dir * CurrentPower, ForceMode.Impulse);
        CanShoot = false;
    }

    public void AllowNextShot()
    {
        CanShoot = true;
    }
}
