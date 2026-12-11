using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class WinScreen : MonoBehaviour
{
    public TextMeshProUGUI winnerText;
    public Image winnerImage;

    public void ShowWinner(string winner, CardDisplay winnerPB)
    {
        if (winner != "" && winner != null)
        {
            gameObject.SetActive(true);
            winnerText.text = winner + " wins!";
            AshesLiveAPI.instance.SetSpriteFromStub(winnerImage, winnerPB.thisCardInfo.imageStub);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}
