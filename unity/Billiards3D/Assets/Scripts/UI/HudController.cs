using UnityEngine;

public class HudController : MonoBehaviour
{
    public PowerBarView PowerBar;
    public TurnBannerView TurnBanner;
    public FoulBannerView FoulBanner;

    public void SetPower(float normalized)
    {
        if (PowerBar != null)
        {
            PowerBar.SetPower(normalized);
        }
    }

    public void SetTurn(bool isPlayerOne)
    {
        if (TurnBanner != null)
        {
            TurnBanner.SetTurn(isPlayerOne);
        }
    }

    public void ShowFoul(bool isFoul)
    {
        if (FoulBanner != null)
        {
            FoulBanner.SetVisible(isFoul);
        }
    }
}
