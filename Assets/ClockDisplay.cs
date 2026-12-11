using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
public class ClockDisplay : MonoBehaviour
{
    public GameObject clockDisplay;
    public double time;
    public TMP_Text timeDisplayText;
    public bool clockActive;

    public Image background;
    public Color activeClockColor;
    public Color inActiveClockColor;
    public Color amberWarningClockColor;
    public Color redWarningClockColor;

    public bool localPlayer;

    public void UpdateClock(bool isClock)
    {
        clockActive = false;
        clockDisplay.SetActive(isClock);
    }
    public void UpdateClock(string clockStartPoint, int gameTimeLimit)
    {

        DateTime dateTime = DateTime.Parse(clockStartPoint, null, System.Globalization.DateTimeStyles.RoundtripKind);
        DateTime now = System.DateTime.Now;
        TimeSpan duration = now - dateTime;
        TimeSpan total = TimeSpan.FromMinutes(gameTimeLimit);
        clockActive = true;
        time = total.TotalSeconds - duration.TotalSeconds;
        UpdateText();
        clockDisplay.SetActive(true);
    }
    public void UpdateClock(GamePlayClock clockInfo)
    {
        clockActive = !clockInfo.paused && clockInfo.mode != "stop";
        time = clockInfo.timeLeft;
        if (time < 0)
        {
            time = 0;
        }
        UpdateText();
        clockDisplay.SetActive(true);
        
    }
    public void Update()
    {
        if (clockActive)
        {
            time -= Time.deltaTime;
            if (time < 0)
            {
                time = 0;
            }
            UpdateText();
        }
    }
    public void UpdateText()
    {
        timeDisplayText.text = (int)TimeSpan.FromSeconds(time).Minutes + ":" + (int)TimeSpan.FromSeconds(time).Seconds;
        if (clockActive)
        {
            int minsLeft = TimeSpan.FromSeconds(time).Minutes;
            if (!localPlayer || minsLeft > 15)
            {
                background.color = activeClockColor;
            }
            else if (minsLeft > 8)
            {
                background.color = amberWarningClockColor;
            }
            else
            {
                background.color = redWarningClockColor;
            }
        }
        else
        {
            background.color = inActiveClockColor;
        }
    }
}
