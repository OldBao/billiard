using UnityEngine;
using UnityEngine.UI;

public class TurnBannerView : MonoBehaviour
{
    public Text Label;
    public string PlayerOneText = "Player 1";
    public string PlayerTwoText = "Player 2";

    public void SetTurn(bool isPlayerOne)
    {
        if (Label == null)
        {
            return;
        }

        Label.text = isPlayerOne ? PlayerOneText : PlayerTwoText;
    }
}
