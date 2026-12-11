using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Newtonsoft.Json;

public class LoginUI : MonoBehaviour
{
    public TMP_InputField usernameField;
    public TMP_InputField passwordField;
    public TMP_Text errorMessage;
    public GameObject loginCanvas;
    public GameObject eloCanvas;
    public GameObject connectingScreen;
    public static LoginUI instance;


    public void Awake()
    {
        instance = this;
    }

    public void Start()
    {
        if (GlobalManager.instance.useLocalWebsite)
        {
            usernameField.text = "AshesAppTest1";
            passwordField.text = "password123";
        }
        string savedRefreshToken = PlayerPrefs.GetString("ashtekiRefreshToken");
        LoginNamespace.RefreshToken savedToken = JsonConvert.DeserializeObject<LoginNamespace.RefreshToken>(savedRefreshToken);
        if (savedToken != null)
        {
            Debug.Log("Saved login refesh token found");
            //AshtekiAPIManager.instance.LoginTriggerFromSavedRefreshToken(savedToken);
            TryLogin(false, savedToken);
        }
        else
        {
            Debug.Log("No saved login refesh token");
        }
    }
    public void TryLogin(bool reconnecting)
    {
        TryLogin(reconnecting, null);
    }
    public void TryLogin(bool reconnecting, LoginNamespace.RefreshToken savedToken)
    {
        errorMessage.text = "Attempting Login";
        AshtekiAPIManager.instance.LoginTrigger(savedToken, usernameField.text,passwordField.text,
            (requestFailure) =>
            {
                loginCanvas.SetActive(true);
                if (requestFailure != null)
                {
                    errorMessage.text = requestFailure.message;
                }
                else if (savedToken != null)
                {
                    errorMessage.text = "";
                }
                else
                {
                    errorMessage.text = "Failed To Connect To Ashteki";
                }
            },
            () =>
            {
                loginCanvas.SetActive(false);
                //eloCanvas.SetActive(true);
                //EloUI.instance.DisplayElo();
                GameManagementUI.instance.DisplayBar();
                AshtekiSocket.instance.ConnectTrigger();
                if (!reconnecting)
                {
                    connectingScreen.SetActive(true);
                }
            });
    }
}
