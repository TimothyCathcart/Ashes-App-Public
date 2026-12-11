using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameplayPlayerDisplay : MonoBehaviour
{
    public PlayDisplayParent displayParent;

    public User thisUser;

    public void UpdateGameState(GamePlayPlayer playerInfo, User newUser)
    {
        thisUser = newUser;
        displayParent.UpdateGameState(playerInfo);
    }

    public void UpdateSpacingFromContentWidth()
    {
        displayParent.UpdateSpacingFromContentWidth();
    }
    public void UpdateSpacingAfterBattleVisuals()
    {
        displayParent.UpdateSpacingAfterBattleVisuals();
    }

    public void HidePileContents()
    {
        displayParent.HidePileContents();
    }

    public void Concede()
    {
        AshtekiSocket.instance.Concede(thisUser.username);
    }
    public void Leave()
    {
        AshtekiSocket.instance.LeaveGameTrigger(AshtekiSocket.instance.GameConnectionID);
    }
}
