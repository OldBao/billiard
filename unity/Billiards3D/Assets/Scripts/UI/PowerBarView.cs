using UnityEngine;
using UnityEngine.UI;

public class PowerBarView : MonoBehaviour
{
    public Slider Slider;

    public void SetPower(float normalized)
    {
        if (Slider == null)
        {
            return;
        }

        Slider.value = Mathf.Clamp01(normalized);
    }
}
