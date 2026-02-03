using UnityEngine;
using UnityEngine.UI;

public class FoulBannerView : MonoBehaviour
{
    public GameObject Root;
    public Text Label;
    public string FoulText = "Foul";

    public void SetVisible(bool visible)
    {
        if (Root != null)
        {
            Root.SetActive(visible);
        }
        if (Label != null && visible)
        {
            Label.text = FoulText;
        }
    }
}
