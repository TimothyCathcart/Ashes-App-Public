using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Globalization;
using System.Text.RegularExpressions;

public class CardAbilityDisplay : MonoBehaviour
{
    public TMPro.TextMeshProUGUI abilityNumber;
    public Image icon;

    public List<string> abilityNames = new List<string>();
    public List<Sprite> abilitySprites = new List<Sprite>();
    public List<string> abilityNameDisplays = new List<string>();

    public TMPro.TextMeshProUGUI abilityNameDisplay;
    public GameObject hoverTip;

    // Update is called once per frame
    public void UpdateDisplay(string abilityName, int abilityValue)
    {
        
        if (abilityValue > 1)
        {
            abilityNumber.text = abilityValue.ToString();
        }
        else
        {
            abilityNumber.text = "";
        }
        icon.sprite = abilitySprites[abilityNames.IndexOf(abilityName)];
        abilityNameDisplay.text = abilityNameDisplays[abilityNames.IndexOf(abilityName)];
    }

    public void OnPointerEnter()
    {
        hoverTip.SetActive(true);
    }
    public void OnPointerExit()
    {
        hoverTip.SetActive(false);
    }
}
