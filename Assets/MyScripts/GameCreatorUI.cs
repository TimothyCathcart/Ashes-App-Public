using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class GameCreatorUI : MonoBehaviour
{
    public static GameCreatorUI instance;
    public void Awake()
    {
        instance = this;
    }

    public TMP_InputField nameField;
    public Toggle rankedToggle;
    public Toggle allowSpectatorsToggle;
    public Toggle openHandsToggle;
    public Toggle showHandsToggle;
    public Toggle timeLimitToggle;
    public Toggle chessTimerToggle;
    public TMP_InputField timeLimitField;
    public TMP_InputField passwordField;
    public TMP_Dropdown formatDropdown;
    public GameObject createGameUI;
    public TMP_Dropdown presetDropdown;
    public string label;

    public void CreateGame()
    {
        GameDetials newDetails = new GameDetials();
        newDetails.label = label;
        newDetails.name = nameField.text;
        if (rankedToggle.isOn)
        {
            newDetails.gameType = "competitive";
            newDetails.ranked = true;
        }
        else
        {
            newDetails.gameType = "casual";
            newDetails.ranked = false;
        }
        newDetails.gameFormat = formatDropdown.options[formatDropdown.value].text;

        if (newDetails.gameFormat == "Coal Off!") { newDetails.gameFormat = "coaloff"; }
        else if (newDetails.gameFormat == "Adventure Party") { newDetails.gameFormat = "aparty"; }
        else if (newDetails.gameFormat == "Precon") { newDetails.gameFormat = "precon"; }
        else if (newDetails.gameFormat == "First Adventure") { newDetails.gameFormat = "firstadventure"; }
        else if (newDetails.gameFormat == "Constructed") { newDetails.gameFormat = "constructed"; }
        if (chessTimerToggle.isOn)
        {
            newDetails.clockType = "chess";
        }
        else
        {
            newDetails.clockType = "timer";
        }
        newDetails.allowSpectators = allowSpectatorsToggle.isOn;
        newDetails.openHands = openHandsToggle.isOn;
        newDetails.showHand = showHandsToggle.isOn;
        float.TryParse(timeLimitField.text, out newDetails.gameTimeLimit);
        newDetails.useGameTimeLimit = timeLimitToggle.isOn;
        newDetails.password = passwordField.text;

        createGameUI.SetActive(false);
        AshtekiSocket.instance.NewGameTrigger(newDetails);
    }

    public void HideGameCreation()
    {
        createGameUI.SetActive(false);
    }

    public void ChangePreset()
    {
        if (presetDropdown.options[presetDropdown.value].text == "Phoenix League")
        {
            label = "PHX";
            rankedToggle.isOn = true;
            timeLimitToggle.isOn = true;
            chessTimerToggle.isOn = false;
            timeLimitField.text = "60";
            formatDropdown.value = 4;
        }
        else if (presetDropdown.options[presetDropdown.value].text == "First Five League")
        {
            label = "FFL";
            rankedToggle.isOn = false;
            timeLimitToggle.isOn = false;
        }
        else
        {
            label = "";
        }
    }
}
