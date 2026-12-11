using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using SocketIOClient;
using SocketIOClient.Newtonsoft.Json;
using System.Collections.Specialized;
using Newtonsoft.Json;

public class AshtekiSocket : MonoBehaviour
{
    public const string ashtekiLiveWebsiteBaseStringWSS = "wss://ashteki.com";
    public const string ashtekiLocalWebsiteBaseStringWSS = "ws://localhost:4000";
    public const string ashtekiLocalWebsiteBaseStringAndriodWSS = "ws://192.168.4.27:4000";
    public string currentWebsiteBaseStringWSS = "";

    public SocketIOUnity lobbySocket;
    public SocketIOUnity gameSocket;
    public string newGameTry;
    public static AshtekiSocket instance;

    public GameObject reconnectingImage;

    public bool reconnecting;
    public Coroutine checkGameCoroutine;
    public Coroutine checkLobbyCoroutine;

    public string GameConnectionID;

    public void Awake()
    {
        instance = this;
    }


    public void Start()
    {
        if (GlobalManager.instance.useLocalWebsite)
        {
            if (!Application.isEditor && Application.platform == RuntimePlatform.Android || (Application.isEditor && GlobalManager.instance.forceUseInternet))
            {
                currentWebsiteBaseStringWSS = ashtekiLocalWebsiteBaseStringAndriodWSS;
            }
            else
            {
                currentWebsiteBaseStringWSS = ashtekiLocalWebsiteBaseStringWSS;
            }
        }
        else
        {
            currentWebsiteBaseStringWSS = ashtekiLiveWebsiteBaseStringWSS;
        }
    }
    public void NewGameTrigger(GameDetials newDetails)
    {
        StartCoroutine(NewGameSquence(newDetails));
    }
    public void ConnectTrigger()
    {
        StartCoroutine(ConnectionSquence());
    }

    public void JoinGameTrigger(GameFormat gameFormat)
    {
        GameCreatorUI.instance.HideGameCreation();
        Debug.Log("TryToJoin:" + gameFormat.id);
        lobbySocket.Emit("joingame",
           new object[]
           {
               gameFormat.id,
               ""
           }
           );
    }
    public void SpectateGameTrigger(GameFormat gameFormat)
    {
        Debug.Log("TryToSpec:" + gameFormat.id);
        lobbySocket.Emit("watchgame",
           new object[]
           {
               gameFormat.id,
               ""
           }
           );
    }
    public void StartGameTrigger(GameFormat gameFormat)
    {
        GameCreatorUI.instance.HideGameCreation();
        Debug.Log("TryToStart:" + gameFormat.id);
        lobbySocket.Emit("startgame",
           new object[]
           {
               gameFormat.id,
           }
           );
        DeckSelectionManager.instance.Close();
    }

    public void LeaveGameTrigger(string gameID)
    {
        if (gameID != "" && gameID != null)
        {
            Debug.Log("TryToLeave:" + gameID);
            lobbySocket.Emit("leavegame");
            if (gameSocket != null)
            {
                gameSocket.Disconnect();
            }
            AnimationHandler.instance.CancelAllAnimations();
            GameplayManager.instance.ResetManager();
            GameplayManager.instance.gamePlayUI.SetActive(false);
            GameManagementUI.instance.DisplayBar();
            DeckSelectionManager.instance.Close();
            if (checkGameCoroutine != null)
            {
                StopCoroutine(checkGameCoroutine);
                checkGameCoroutine = null;
            }
        }

    }

    public void SelectDeckTrigger(GameFormat gameFormat, DeckInfoDeck deckInfo, bool isPrecon)
    {
        Debug.Log("TryToSelectDeck:" + gameFormat.id+ deckInfo.precon_id);
        lobbySocket.Emit("selectdeck",
            new object[]
           {
               gameFormat.id,
               true,
               deckInfo._id,
               isPrecon
           }
           );
    }


    public IEnumerator ConnectionSquence()
    {
        yield return StartCoroutine(StartLobbyConnection());

        lobbySocket.Emit("authenticate",
           new object[]
           {
                AshtekiAPIManager.instance.storedToken
           });
    }
    public IEnumerator NewGameSquence(GameDetials newDetails)
    {
        lobbySocket.Emit("newgame",
               newDetails);
        /*
        socket.Emit("newgame",
            new Dictionary<string, string>
            {
                { "name","TestGame" },
                { "password","" },
                { "gameFormat","coaloff" }
            });
        */
        yield return true;
    }

    public void ConnectToGame(HandOffGame rootHandOff)
    {
        StartCoroutine(StartGameConnection(rootHandOff));
    }

    public IEnumerator StartGameConnection(HandOffGame game)
    {
        GameConnectionID = game.gameId;
        string gameAdress = game.address;
        if (!Application.isEditor && Application.platform == RuntimePlatform.Android || (Application.isEditor && GlobalManager.instance.forceUseInternet))
        {
            gameAdress = gameAdress.Replace("localhost", "192.168.4.27");
        }
        string uriAdress = "";
        if (GlobalManager.instance.useLocalWebsite)
        {
            uriAdress =  "ws://" + gameAdress + ":"+game.port.ToString();
        }
        else
        {
            uriAdress = "wss://" + gameAdress;
        }
        var uri = new Uri(uriAdress);
        Debug.Log(uri);
        if (gameSocket != null)
        {
            gameSocket.Disconnect();
        }

        gameSocket = new SocketIOUnity(uri, new SocketIOOptions
        {
            Path = "/"+game.name+"/socket.io",
            Reconnection = true,
            ReconnectionDelay = 1000,
            ReconnectionDelayMax = 5000,
            ReconnectionAttempts = int.MaxValue,
            Query = new Dictionary<string, string>
            {
                {"token", AshtekiAPIManager.instance.storedToken}
            },
            EIO = 4,
            Transport = SocketIOClient.Transport.TransportProtocol.WebSocket,
        }); ;
        gameSocket.JsonSerializer = new NewtonsoftJsonSerializer();

        gameSocket.OnConnected += (sender, e) =>
        {

            Debug.Log("GameConnected");
        };

        gameSocket.OnError += (sender, e) =>
        {
            Debug.Log("GameError: " + e);
        };

        gameSocket.OnPing += (sender, e) =>
        {
            //Debug.Log("GamePing");
        };


        gameSocket.OnPong += (sender, e) => {
            //Debug.Log("GamePong");
        };

        gameSocket.OnReconnectAttempt += (sender, e) =>
        {
            Debug.Log($"{DateTime.Now} Game Reconnecting: attempt = {e}");
        };

        gameSocket.OnAnyInUnityThread((name, response) =>
        {
            if (checkGameCoroutine == null)
            {
                checkGameCoroutine = StartCoroutine(CheckGameConnection());
            }
            Debug.Log("Game Received On " + name + " : " + response + "\n");
            RootGamePlay root = null;
            switch (name)
            {
                case "gamestate":
                    // Modify the JSON string to include the root object
                    string json = response.ToString();
                    json = json.Substring(1, json.Length - 2);
                    root = JsonConvert.DeserializeObject<RootGamePlay>(json);
                    GameplayManager.instance.UpdateGame(root);
                    LoginUI.instance.connectingScreen.SetActive(false);
                    break;
                case "cleargamestate":
                    AnimationHandler.instance.CancelAllAnimations();
                    GameplayManager.instance.ResetManager();
                    GameplayManager.instance.gamePlayUI.SetActive(false);
                    GameplayManager.instance.oldData = null;
                    GameManagementUI.instance.DisplayBar();
                    DeckSelectionManager.instance.Close();
                    // Modify the JSON string to include the root object
                    break;
                default:
                    // code block
                    break;
            }
        });

        gameSocket.Connect();
        yield return new WaitUntil(() => gameSocket.Connected == true);
        if (checkGameCoroutine == null)
        {
            checkGameCoroutine = StartCoroutine(CheckGameConnection());
        }
    }

    public IEnumerator StartLobbyConnection()
    {
        if (lobbySocket!= null)
        {
            lobbySocket.Disconnect();
        }

        Debug.Log("StartingLobbyConnection");
        var uri = new Uri(currentWebsiteBaseStringWSS);
        lobbySocket = new SocketIOUnity(uri, new SocketIOOptions
        {
            Reconnection = true,
            ReconnectionDelay = 1000,
            ReconnectionDelayMax = 5000,
            ReconnectionAttempts = int.MaxValue,
            Query = new Dictionary<string, string>
            {
                //{"token", AshtekiAPIManager.instance.storedToken}, // This doesn't actually do anything we connect anyway so pronanly not authenticating properly.
            },
            EIO = 4,
            Transport = SocketIOClient.Transport.TransportProtocol.WebSocket,
        });
        lobbySocket.JsonSerializer = new NewtonsoftJsonSerializer();

        lobbySocket.OnConnected += (sender, e) => {
            Debug.Log("LobbyConnected");
            
        };

        lobbySocket.OnError += (sender, e) => {
            Debug.Log("LobbyError: " + e);
        };

        lobbySocket.OnPing += (sender, e) => {
            //Debug.Log("LobbyPing");
        };
        lobbySocket.OnReconnectAttempt += (sender, e) =>
        {
            Debug.Log($"{DateTime.Now} Lobby Reconnecting: attempt = {e}");
        };

        lobbySocket.OnAnyInUnityThread((name, response) =>
        {
            if (reconnecting)
            {
                reconnecting = false;
                reconnectingImage.SetActive(false);
                lobbySocket.Disconnect();
                ConnectTrigger();
            }
            else
            {
                if (checkLobbyCoroutine == null)
                {
                    checkLobbyCoroutine = StartCoroutine(CheckLobbyConnection());
                }

                Debug.Log("Lobby Received On " + name + " : " + response + "\n");
                string modifiedJson = "";
                RootObject root = null;
                switch (name)
                {
                    case "newgame":
                        // Modify the JSON string to include the root object
                        string json = response.ToString();
                        json = json.Substring(1, json.Length - 2);
                        modifiedJson = "{\"games\":" + json + "}";
                        root = JsonConvert.DeserializeObject<RootObject>(modifiedJson);
                        AllGamesLobby.instance.NewGamePreview(root, true);
                        break;
                    case "removegame":
                        json = response.ToString();
                        json = json.Substring(1, json.Length - 2);
                        modifiedJson = "{\"games\":" + json + "}";
                        root = JsonConvert.DeserializeObject<RootObject>(modifiedJson);
                        AllGamesLobby.instance.RemoveGamePreview(root);
                        break;
                    case "games":
                        json = response.ToString();
                        json = json.Substring(1, json.Length - 2);
                        modifiedJson = "{\"games\":" + json + "}";
                        root = JsonConvert.DeserializeObject<RootObject>(modifiedJson);
                        AllGamesLobby.instance.ClearAllPreviews();
                        AllGamesLobby.instance.NewGamePreview(root, false);
                        break;
                    case "gamestate":
                        json = response.ToString();
                        modifiedJson = "{\"games\":" + json + "}";
                        root = JsonConvert.DeserializeObject<RootObject>(modifiedJson);
                        AllGamesLobby.instance.NewGamePreview(root, false);
                        break;
                    case "updategame":
                        json = response.ToString();
                        json = json.Substring(1, json.Length - 2);
                        modifiedJson = "{\"games\":" + json + "}";
                        root = JsonConvert.DeserializeObject<RootObject>(modifiedJson);
                        AllGamesLobby.instance.NewGamePreview(root, false);
                        break;
                    case "handoff":
                        LoginUI.instance.connectingScreen.SetActive(true);
                        json = response.ToString();
                        json = json.Substring(1, json.Length - 2);
                        //modifiedJson = "{\"games\":" + json + "}";
                        HandOffGame rootHandOff = JsonConvert.DeserializeObject<HandOffGame>(json);
                        ConnectToGame(rootHandOff);
                        break;
                    default:
                        // code block
                        break;
                }
            }
        });

        lobbySocket.OnPong += (sender, e) => {
            //Debug.Log("LobbyPong");
        };

        lobbySocket.Connect();
        

        yield return new WaitUntil(() => lobbySocket.Connected == true);
        if (checkLobbyCoroutine == null)
        {
            checkLobbyCoroutine = StartCoroutine(CheckLobbyConnection());
        }
    }

    public IEnumerator CheckLobbyConnection()
    {
        yield return new WaitForSeconds(10f);

        while (lobbySocket.Connected)
        {
            AshtekiAPIManager.instance.AuthenticateAgainTrigger();

            yield return new WaitForSeconds(5f);
        }
        RefreshConnection();
        checkLobbyCoroutine = null;
    }

    public IEnumerator CheckGameConnection()
    {
        yield return new WaitForSeconds(10f);

        while (gameSocket.Connected)
        {
            AshtekiAPIManager.instance.AuthenticateAgainTrigger();
            yield return new WaitForSeconds(5f);
        }
        RefreshConnection();
        checkGameCoroutine = null;
    }

    public void CardClicked(string userName, string cardUuid)
    {
        //Debug.Log("Card Clicked: "+cardUuid+userName);
        gameSocket.Emit("game",
            new object[]
            { 
                "cardClicked",
                cardUuid
            }
            );
    }
    public void DiceClicked(string userName, string diceUuid)
    {
        //Debug.Log("Card Clicked: "+cardUuid+userName);
        gameSocket.Emit("game",
            new object[]
            {
                "dieClicked",
                diceUuid
            }
            );
    }

    public void LobbyChatMessage(string message)
    {
        //Debug.Log("Card Clicked: "+cardUuid+userName);
        lobbySocket.Emit("chat",
            message);
    }
    public void ToggleManualMode()
    {
        gameSocket.Emit("game",
               new object[]
               {
                "toggleManualMode"
               }
               );

    }
    public void CardMenuItemClicked(GamePlayCard manualModeCard, ManualCommand commandClicked)
    {
        gameSocket.Emit("game",
                  new object[]
                  {
                "menuItemClick",
                manualModeCard.uuid,
                commandClicked
                  }
                  );
    }

    public void DieMenuItemClicked(GamePlayDie manualModeDie, ManualCommand commandClicked)
    {
        gameSocket.Emit("game",
                  new object[]
                  {
                "menuItemClick",
                 manualModeDie.uuid,
                commandClicked
                  }
                  );
    }

    public void MenuButtonClicked(string userName, GamePlayButton buttonInfo)
    {
        if (buttonInfo.text != "Confirm" && buttonInfo.text != "Choose top of deck")
        {
            GameplayManager.instance.UnZoomDice();
        }
        if (buttonInfo.arg != null)
        {
            if (buttonInfo.arg.stringArg != null)
            {
                //Debug.Log(buttonInfo.arg.stringArg);
                gameSocket.Emit("game",
                new object[]
                {
                buttonInfo.command,
                buttonInfo.arg.stringArg,
                buttonInfo.uuid,
                buttonInfo.method,
                }
                );
            }
            else
            {
                //Debug.Log(buttonInfo.arg.intArg);
                gameSocket.Emit("game",
               new object[]
               {
                buttonInfo.command,
                buttonInfo.arg.intArg,
                buttonInfo.uuid,
                buttonInfo.method,
               }
               );
            }
        }
        else
        {
            gameSocket.Emit("game",
                new object[]
                {
                buttonInfo.command,
                null,
                buttonInfo.uuid,
                buttonInfo.method,
                }
                );
        }
    }

    public void Concede(string userName)
    {
        gameSocket.Emit("game",
            new object[]
            {
                "concede",
                userName
            }
            );
    }

    public void SendChatMessageTrigger(string message)
    {
        gameSocket.Emit("game",
            new object[]
            {
                "chat",
                message
            }
            );
    }

    private void OnDestroy()
    {
        if (lobbySocket != null)
        {
            lobbySocket.Disconnect();
        }
        if (gameSocket != null)
        {
            gameSocket.Disconnect();
        }
    }

    public void RefreshConnection()
    {
        if (!reconnecting)
        {
            reconnecting = true;
            reconnectingImage.SetActive(true);
            /*
            GameplayManager.instance.gamePlayUI.SetActive(false);
            
            GameManagementUI.instance.HideBar();
            DeckSelectionManager.instance.Close();
            
            LoginUI.instance.loginCanvas.SetActive(true);

            if (lobbySocket != null)
            {
                lobbySocket.Disconnect();
            }
            if (gameSocket != null)
            {
                gameSocket.Disconnect();
            }*/
        }
    }

    public void ManualModeDragCard(CardDisplay card, ZoneDisplay zone)
    {
        GameplayManager.instance.manualModeMenu.SetActive(false);
        gameSocket.Emit("game",
            new object[]
            {
                "drop",
                card.thisCardInfo.uuid,
                card.thisCardInfo.location,
                zone. nameID
            }
            );
    }

    public void ManualModeDragCard(CardDisplay card, string pileName)
    {
        GameplayManager.instance.manualModeMenu.SetActive(false);
        gameSocket.Emit("game",
            new object[]
            {
                "drop",
                card.thisCardInfo.uuid,
                card.thisCardInfo.location,
                pileName
            }
            );
    }
}

[System.Serializable]
public class RootObject
{
    public GameFormat[] games;
}


[System.Serializable]
public class GameFormat
{
    public bool allowSpectators;
    public string createdAt;
    public string gameFormat;
    public bool gamePrivate;
    public string gameType;
    public int gameTimeLimit;
    public string id;
    public string label;
    public string name;
    public bool needsPassword;
    public string owner;
    public Dictionary<string, Player> players;
    public bool started;
    public bool swap;
    public Player[] spectators;
    public bool solo;
    public bool useGameTimeLimit;
    public string clockType;

    public bool showHand;
    public bool openHands;

    public List<GamePlayMessage> messages { get; set; }
}

[System.Serializable]
public class Player
{
    public string avatar;
    public Deck deck;
    public string id;
    public string name;
    public bool owner;
    public string role;
    public int gamesPlayed;
    public int eloRating;
}

[System.Serializable]
public class Deck
{
    public bool selected;
    public Status status;
    public string name;
    public string pbStub;
}

[System.Serializable]
public class Status
{
    public bool basicRules;
    public bool legalToPlay;
    public bool hasConjurations;
    public bool tenDice;
    public bool uniques;
    public bool noUnreleasedCards;
    public bool officialRole;
}

[System.Serializable]
public class GameDetials
{
    public float gameTimeLimit;
    public string gameFormat;
    public string gameType;
    public bool showHand;
    public bool openHands;
    public bool allowSpectators;
    public bool useGameTimeLimit;
    public string clockType;
    public string password;
    public string name;
    public bool ranked;
    public string label;
}

[System.Serializable]
public class UserSettings
{
    public string cardSize;
    public string background;
    public string avatar;
    public object customBackground;
    public OptionSettings optionSettings;
}

[System.Serializable]
public class OptionSettings
{
    public bool orderForcedAbilities;
    public bool confirmOneClick;
    public bool leftMode;
    public bool compactLayout;
    public int bluffTimer;
    public int alertTimer;
    public bool alwaysGroupTactics;
}

[System.Serializable]
public class User
{
    public string id;
    public string avatar;
    public string username;
    public string email;
    public UserSettings settings;
    public object permissions;
    public bool verified;
    public List<object> blockList;
    public int gamesPlayed;
    public int rankedGamesPlayed;
    public string role;
}

[System.Serializable]
public class HandOffGame
{
    public string address;
    public string authToken;
    public string gameId;
    public string name;
    public int port;
    public string protocol;
    public User user;
}
