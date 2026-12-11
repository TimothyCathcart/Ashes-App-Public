using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class DiceDisplay : MonoBehaviour
{
    public Dictionary<string, string> primaryDiceColours = new Dictionary<string, string>()
    {
        { "ceremonial", "#ee3342" },
        { "charm", "#f7e442" },
        { "illusion", "#8bc7ea" },
        { "natural", "#cedb00" },
        { "divine", "#b58a2b" },
        { "sympathy", "#e3c2af" },
        { "time", "#dfdfdf" },
        { "rage", "#e41d1d" }
    };

    public Dictionary<string, string> secondaryDiceColours = new Dictionary<string, string>()
    {
        { "ceremonial", "#111821" },
        { "charm", "#f34f98" },
        { "illusion", "#490d67" },
        { "natural", "#004a98" },
        { "divine", "#f2f2f2" },
        { "sympathy", "#119981" },
        { "time", "#9a2e36" },
        { "rage", "#f1daa6" }
    };

    public Dictionary<string, string> fontSymbols = new Dictionary<string, string>()
{
    {"basic", "" },
    { "discard", "" },
    { "exhaust", "" },
    { "main", "" },
    { "side", "" },
    { "ceremonialclass", "" },
    { "ceremonialpower", "" },
    { "charmclass", "" },
    { "charmpower", "" },
    { "illusionclass", "" },
    { "illusionpower", "" },
    { "naturalclass", "" },
    { "naturalpower", "" },
    { "divineclass", "" },
    { "divinepower", "" },
    { "sympathyclass", "" },
    { "sympathypower", "" },
    { "timeclass", "" },
    { "timeclassprojectphoenix", "" },
    { "timepower", "" },
    { "timepowerprojectphoenix", "" },
    { "redrains", "" }
};

    public Image diceBackground;
    public TMP_Text diceText;

    public GamePlayDie thisDiceInfo;
    public User user;
    public Outline selected;
    public GameObject unselectable;

    public TMP_Text diceTextAnimated;

    public GameObject diceUseAnimation;

    public bool animating;

    public void UpdateDiceVisual(PromptTargetInfo newDiceInfo)
    {
        UpdateDiceVisual(newDiceInfo.magic, newDiceInfo.level);
    }

    public void UpdateDiceVisual(GamePlayDie newDiceInfo, User newUser, bool newDice)
    {
        user = newUser;
        Color myColor;
        if (newDiceInfo.exhausted)
        {
            myColor = Color.grey;
        }
        else
        {
            ColorUtility.TryParseHtmlString(secondaryDiceColours[newDiceInfo.magic], out myColor);
        }

        diceBackground.color = myColor;
        if (newDiceInfo.exhausted)
        {
            myColor = Color.black;
        }
        else
        {
            ColorUtility.TryParseHtmlString(primaryDiceColours[newDiceInfo.magic], out myColor);
        }
        diceText.color = myColor;

        if (newDiceInfo.level == "basic")
        {
            diceText.text = fontSymbols[newDiceInfo.level];
        }
        else
        {
            diceText.text = fontSymbols[newDiceInfo.magic + newDiceInfo.level];
        }
        diceTextAnimated.text = diceText.text;
        selected.enabled = newDiceInfo.selected;
        unselectable.SetActive(newDiceInfo.unselectable);

        if (!newDice)
        {
            if (newDiceInfo.exhausted && !thisDiceInfo.exhausted)
            {
                AnimationHandler.instance.AddDiceUsedAnimation(this);
            }
        }
        
        thisDiceInfo = newDiceInfo;
    }
    public void EnableVisuals(bool enabled)
    {
        diceText.enabled = enabled;
        diceBackground.enabled = enabled;
        selected.enabled = false;
        unselectable.SetActive(false);
    }
    public void UpdateDiceVisual(string magic, string level)
    {
        Color myColor;
        if (magic != "" && magic != null)
        {
            ColorUtility.TryParseHtmlString(secondaryDiceColours[magic], out myColor);
        }
        else
        {
            myColor = Color.grey;
        }
        diceBackground.color = myColor;
        if (magic != "" && magic != null)
        {
            ColorUtility.TryParseHtmlString(primaryDiceColours[magic], out myColor);
        }
        else
        {
            myColor = Color.black;
        }
        diceText.color = myColor;

        if (level == "basic")
        {
            diceText.text = fontSymbols[level];
        }
        else
        {
            diceText.text = fontSymbols[magic +level];
        }
        diceTextAnimated.text = diceText.text;
        selected.enabled = false;
        unselectable.SetActive(false);
    }

    public void OnClick()
    {
        if (!animating && !GameplayManager.instance.spectating)
        {
            if (GameplayManager.instance.manualMode)
            {
                GameplayManager.instance.PopulateManualModeMenu(this, "main");
            }
            else
            {
                GameplayManager.instance.TryToFastPlayDie(thisDiceInfo);
                AshtekiSocket.instance.DiceClicked(user.username, thisDiceInfo.uuid);
            }
        }
    }
}
