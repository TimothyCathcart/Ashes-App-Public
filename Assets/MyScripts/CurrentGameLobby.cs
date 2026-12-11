using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CurrentGameLobby : GameLobbyPreview
{
    public void LeaveGame()
    {
        AshtekiSocket.instance.LeaveGameTrigger(gameInfo.id);
    }
}
