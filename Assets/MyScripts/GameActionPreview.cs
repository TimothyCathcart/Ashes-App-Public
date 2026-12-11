using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameActionPreview : MonoBehaviour
{
    public Image cardImage;
    public DiceDisplay dicePreview;

    public void UpdateVisuals(PromptTargetInfo info)
    {
        if (info.type == "card" 
            || info.type.Contains("Ready Spell")
            || info.type.Contains("Action Spell")
            || info.type.Contains("Conjuration")
            || info.type.Contains("Ally")
            || info.type.Contains("Phoenixborn")
            || info.type.Contains("Reaction Spell")
            || info.type.Contains("Alteration Spell"))
        {
            cardImage.color = Color.white;
            AshesLiveAPI.instance.SetSpriteFromStub(cardImage, info.imageStub);
            dicePreview.gameObject.SetActive(false);
        }
        else if (info.type == "die")
        {
            cardImage.color = Color.clear;

            dicePreview.gameObject.SetActive(true);
            dicePreview.UpdateDiceVisual(info);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}
