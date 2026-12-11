using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using SocketIOClient;
using SocketIOClient.Newtonsoft.Json;
using UnityEngine.UI;
using Newtonsoft.Json.Linq;
using TMPro;
public class GameManagementUI : MonoBehaviour
{
    public SocketIOUnity socket;

    public static GameManagementUI instance;
    public GameObject navigationBarUI;

    public GameObject createGameUI;
    public TMP_Dropdown presetDropdown;

    public void Awake()
    {
        instance = this;
    }

    public void NewGameTrigger()
    {
        createGameUI.SetActive(true);
        presetDropdown.value = 0;
    }

    public void DisplayBar()
    {
        navigationBarUI.SetActive(true);
    }
    public void HideBar()
    {
        navigationBarUI.SetActive(false);
    }
}
