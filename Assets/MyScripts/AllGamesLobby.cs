using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
public class AllGamesLobby : MonoBehaviour
{
    public GameObject gamePreviewsCanvas;
    public GameObject gamePreviewPrefab;
    public Transform gamePreviewsLayoutgroup;
    public List<GameLobbyPreview> currentPreviews = new List<GameLobbyPreview>();
    public GameObject currentGameLobbyObject;
    public CurrentGameLobby currentGameLobby;

    public static AllGamesLobby instance;
    public bool thisUserInGame = false;

    public GameFormat currentGameInfo;

    public GameObject createNewGameButton;

    public TMPro.TextMeshProUGUI currentGameCountTextDisplay;

    public void Awake()
    {
        instance = this;
    }

    public void HideAllPreviews()
    {
        currentGameLobbyObject.SetActive(false);
        foreach (GameLobbyPreview preview in currentPreviews)
        {
            preview.gameObject.SetActive(false);
        }
    }
    public void ShowPreviews()
    {
        foreach (GameLobbyPreview preview in currentPreviews)
        {
            preview.gameObject.SetActive(true);
        }
    }

    public void SendLobbyChatMessage(string lobbyMessage)
    {
        AshtekiSocket.instance.LobbyChatMessage(lobbyMessage);
    }

    public void NewGamePreview(RootObject games, bool newGame)
    {
        CheckForNewCurrentGameAndUpdate(games);
        foreach (GameFormat game in games.games)
        {
            GameLobbyPreview matchingPreview = null;
            foreach (GameLobbyPreview preview in currentPreviews)
            {
                matchingPreview = checkForMatchingPreviewAlreadExists(game);
            }
            if (matchingPreview == null)
            {
                GameObject newPreview = Instantiate(gamePreviewPrefab, gamePreviewsLayoutgroup);
                GameLobbyPreview newPreviewScript = newPreview.GetComponent<GameLobbyPreview>();
                currentPreviews.Add(newPreviewScript);
                UpdatePreviewWithInfo(newPreviewScript, game, thisUserInGame);
            }
            else
            {
                UpdatePreviewWithInfo(matchingPreview, game, thisUserInGame);
            }
        }
        CheckCurrentGameStillExists();
        foreach (GameLobbyPreview preview in currentPreviews)
        {
            UpdatePreviewVisuals(preview, thisUserInGame, newGame);
        }
        
        createNewGameButton.SetActive(!thisUserInGame);
        if (!thisUserInGame)
        {
            GameManagementUI.instance.DisplayBar();
            AnimationHandler.instance.CancelAllAnimations();
            GameplayManager.instance.ResetManager();
            GameplayManager.instance.gamePlayUI.SetActive(false);
            LoginUI.instance.connectingScreen.SetActive(false);
        }

        UpdateGameCountDisplay();
    }
    public void CheckForNewCurrentGameAndUpdate(RootObject games)
    {
        gamePreviewsCanvas.SetActive(true);
        bool foundThisUserInGame = false;
        foreach (GameFormat game in games.games)
        {
            List<Player> allPlayersInGame = game.players.Values.ToList();
            foreach (Player player in allPlayersInGame)
            {
                if (player.name == AshtekiAPIManager.instance.userLoggedIn.username)
                {
                    //Debug.Log(player.name);
                    foundThisUserInGame = true;
                    break;
                }
            }
            
            List<Player> allSpectatorsInGame = game.spectators.ToList();
            foreach (Player spectator in allSpectatorsInGame)
            {
                if (spectator.name == AshtekiAPIManager.instance.userLoggedIn.username)
                {
                    //Debug.Log("found player");
                    foundThisUserInGame = true;
                    break;
                }
            }
            if (foundThisUserInGame)
            {
                //Debug.Log("New Current Game!");
                UpdatePreviewWithInfo(currentGameLobby, game);
                break;
            }
        }
    }

    public void RemoveGamePreview(RootObject games)
    {
        foreach (GameFormat game in games.games)
        {
            GameLobbyPreview matchingPreview = checkForMatchingPreviewAlreadExists(game);

            if (matchingPreview != null)
            {
                currentPreviews.Remove(matchingPreview);
                Destroy(matchingPreview.gameObject);
            }
        }
        CheckCurrentGameStillExists();
        createNewGameButton.SetActive(!thisUserInGame);
        UpdateGameCountDisplay();
    }

    public void UpdateGameCountDisplay()
    {
        if (currentPreviews.Count == 1)
        {
            currentGameCountTextDisplay.text = "1 Game";
        }
        else
        {
            currentGameCountTextDisplay.text = currentPreviews.Count.ToString() + " Games";
        }
    }

    public void ClearAllPreviews()
    {
        List<GameLobbyPreview> currentPreviewsTemp = new List<GameLobbyPreview>(currentPreviews);
        foreach (GameLobbyPreview preview in currentPreviewsTemp)
        {
            currentPreviews.Remove(preview);
            Destroy(preview.gameObject);
        }
        currentGameLobbyObject.SetActive(false);
        UpdateGameCountDisplay();
    }

    public void CheckCurrentGameStillExists()
    {
        //Debug.Log("Checking for active game of "+currentGameLobby.gameInfo.owner);
        thisUserInGame = false;
        currentGameInfo = null;
        GameLobbyPreview matchingCurrentPreview = checkForMatchingPreviewAlreadExists(currentGameLobby.gameInfo);
        
        if (matchingCurrentPreview != null)
        {
            //Debug.Log("Found matching active game");
            List<Player> allPlayersInGame = matchingCurrentPreview.gameInfo.players.Values.ToList();
            foreach (Player player in allPlayersInGame)
            {
                //Debug.Log("checking player "+ player.name + " against username "+AshtekiAPIManager.instance.userLoggedIn.username);
                if (player.name == AshtekiAPIManager.instance.userLoggedIn.username)
                {
                    //Debug.Log("found player");
                    currentGameInfo = matchingCurrentPreview.gameInfo;
                    thisUserInGame = true;
                    break;
                }
            }
            if (matchingCurrentPreview.gameInfo.owner == AshtekiAPIManager.instance.userLoggedIn.username 
                && !matchingCurrentPreview.gameInfo.started)
            {
                currentGameInfo = matchingCurrentPreview.gameInfo;
                thisUserInGame = true;
            }
            List<Player> allSpectatorsInGame = matchingCurrentPreview.gameInfo.spectators.ToList();
            foreach (Player spectator in allSpectatorsInGame)
            {
                //Debug.Log("checking player "+ player.name + " against username "+AshtekiAPIManager.instance.userLoggedIn.username);
                if (spectator.name == AshtekiAPIManager.instance.userLoggedIn.username)
                {
                    //Debug.Log("found player");
                    currentGameInfo = matchingCurrentPreview.gameInfo;
                    thisUserInGame = true;
                    break;
                }
            }
        }
        currentGameLobbyObject.SetActive(thisUserInGame);
        if (!thisUserInGame)
        {
            foreach (GameLobbyPreview preview in currentPreviews)
            {
                preview.thisUserInGame = false;
                preview.UpdateVisualsFromInfo(false);
            }
        }
    }

    public GameLobbyPreview checkForMatchingPreviewAlreadExists(GameFormat gameToCheck)
    {
        GameLobbyPreview matchingPreview = null;
        foreach (GameLobbyPreview preview in currentPreviews)
        {
            if (preview.gameInfo.id == gameToCheck.id)
            {
                matchingPreview = preview;
                break;
            }
        }
        return matchingPreview;
    }

    void UpdatePreviewWithInfo(GameLobbyPreview preview, GameFormat gameInfo, bool thisUserInGame)
    {
        preview.gameInfo = gameInfo;
        preview.thisUserInGame = thisUserInGame;
    }

    void UpdatePreviewWithInfo(CurrentGameLobby currentGame, GameFormat gameInfo)
    {
        currentGameLobbyObject.SetActive(true);
        currentGame.gameInfo = gameInfo;
        currentGame.UpdateVisualsFromInfo(false);
    }

    void UpdatePreviewVisuals(GameLobbyPreview preview, bool thisUserInGame, bool newGame)
    {
        preview.thisUserInGame = thisUserInGame;
        preview.UpdateVisualsFromInfo(newGame);
    }
}
