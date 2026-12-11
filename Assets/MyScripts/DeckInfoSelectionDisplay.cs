using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DeckInfoSelectionDisplay : MonoBehaviour
{
    public TMPro.TextMeshProUGUI deckNameDisplay;
    public DeckInfoDeck info;
    public Image PBImage;

    public List<DiceDisplay> diceDisplays = new List<DiceDisplay>();

    public void UpdateDeckDisplay(DeckInfoDeck deckInfo)
    {
        AshesLiveAPI.instance.SetSpriteFromStub(PBImage,deckInfo.phoenixborn[0].id);
        
        info = deckInfo;
        deckNameDisplay.text = deckInfo.name;

        for (int i = 0; i < diceDisplays.Count; i++)
        {
            if (i < deckInfo.dicepool.Count)
            {
                diceDisplays[i].EnableVisuals(true);

                diceDisplays[i].UpdateDiceVisual(deckInfo.dicepool[i].magic, "power");
            }
            else
            {
                diceDisplays[i].EnableVisuals(false);

            }
        }
        
    }

    public void SelectThisDeck()
    {
        DeckSelectionManager.instance.SelectedDeck(this);
    }
}
