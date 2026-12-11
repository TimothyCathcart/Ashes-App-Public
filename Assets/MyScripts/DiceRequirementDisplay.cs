using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DiceRequirementDisplay : MonoBehaviour
{
    public TMPro.TextMeshProUGUI diceCount;
    public DiceDisplay diceDisplay;
    public RectTransform layoutGroup;
    public void UpdateVisuals(DiceRequirment info)
    {
        diceDisplay.UpdateDiceVisual(info.magic, info.level);
        if (info.count.intArg > 1)
        {
            diceCount.gameObject.SetActive(true);
            diceCount.text = info.count.ToString();
        }
        else
        {
            diceCount.gameObject.SetActive(false);
        }
        LayoutRebuilder.ForceRebuildLayoutImmediate(layoutGroup);
    }
}
