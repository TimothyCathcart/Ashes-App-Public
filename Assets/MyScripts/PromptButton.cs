using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PromptButton : MonoBehaviour
{
    public GamePlayButton buttonInfo;
    public User user;
    public void TriggerButton()
    {
        AshtekiSocket.instance.MenuButtonClicked(user.username, buttonInfo);
    }
}
