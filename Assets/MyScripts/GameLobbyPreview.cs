using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.Linq;
using UnityEngine.UI;

public class GameLobbyPreview : MonoBehaviour
{
    public TMP_Text gameTitleText;
    public GameFormat gameInfo;

    public GameObject player1Object;
    public GameObject player2Object;
    public TMP_Text player1Text;
    public TMP_Text player2Text;

    public GameObject joinButton;
    public GameObject watchButton;
    public bool thisUserInGame;
    public GameObject startButton;

    public bool currentlyJoinedGame;
    public GameObject selectDeckButton;
    public TMP_Text player1DeckSelectedText;
    public TMP_Text player2DeckSelectedText;

    public GameObject myDecksTab;
    public GameObject firstAdventureTab;
    public GameObject preconTab;
    public GameObject adventurePartyTab;
    public GameObject buildingBasicsTab;

    public TMP_Text chatDisplay;
    public List<GamePlayMessage> oldMessages = new List<GamePlayMessage>();
    public ScrollRect chatScroll;

    public GameObject TimerIcon;
    public GameObject ChessTimerIcon;
    public GameObject OpenHandsIcon;
    public GameObject ShowSpecsHandsIcon;
    public GameObject PasswordIcon;
    public GameObject NoSpectatorsIcon;

    public Image background;
    public Color normalGameBackground;
    public Color rankedGameBackground;
    public Color soloGameBackground;
    public TMP_Text formatDisplay;
    public void UpdateVisualsFromInfo(bool newGame)
    {
        if (joinButton!= null)
        {
            if (thisUserInGame)
            {
                joinButton.SetActive(false);
                watchButton.SetActive(false);
            }
            else
            {
                if (gameInfo.players.Count >= 2)
                {
                    joinButton.SetActive(false);
                    watchButton.SetActive(true);
                }
                else
                {
                    joinButton.SetActive(true);
                    watchButton.SetActive(false);
                }
                
            }

           
            if (gameInfo.gameType == "competitive")
            {
                background.color = rankedGameBackground;
                formatDisplay.text = "Ranked";
            }
            else if (gameInfo.solo)
            {
                joinButton.SetActive(false);
                watchButton.SetActive(false);
                background.color = soloGameBackground;
                formatDisplay.text = "Solo";
            }
            else
            {
                background.color = normalGameBackground;
                formatDisplay.text = "Unranked";
            }
            TimerIcon.SetActive(gameInfo.useGameTimeLimit);
            ChessTimerIcon.SetActive(gameInfo.clockType == "chess");
            ShowSpecsHandsIcon.SetActive(gameInfo.showHand);
            OpenHandsIcon.SetActive(gameInfo.openHands);
            PasswordIcon.SetActive(gameInfo.needsPassword);
            NoSpectatorsIcon.SetActive(!gameInfo.allowSpectators);
        }
        gameTitleText.text = gameInfo.name;
        player1Object.SetActive(false);
        player2Object.SetActive(false);
        //Debug.Log(gameInfo.players);
        List<Player> allPlayersInGame = gameInfo.players.Values.ToList();

        bool spectator = true;
        bool localPlayerOwner = false;
        foreach (Player player in allPlayersInGame)
        {
            if (player.name == AshtekiAPIManager.instance.userLoggedIn.username)
            {
                spectator = false;
            }
            if (player.owner)
            {
                if (player.name == AshtekiAPIManager.instance.userLoggedIn.username)
                {
                    spectator = false;
                    localPlayerOwner = true;
                }
                player1Object.SetActive(true);
                player1Text.text = player.name;
            }
            else
            {
                player2Object.SetActive(true);
                player2Text.text = player.name;
            } 
        }

        if (startButton != null)
        {
            bool bothPlayersPresentAndReady = false;
            if (allPlayersInGame.Count >= 2)
            {
                bothPlayersPresentAndReady = true;
                foreach (Player player in allPlayersInGame)
                {
                    if (!player.deck.selected)
                    {
                        bothPlayersPresentAndReady = false;
                    }
                }
            }
            startButton.SetActive(bothPlayersPresentAndReady && localPlayerOwner);
        }

        if (currentlyJoinedGame)
        {
            if (gameInfo.messages != null)
            { 
                chatDisplay.text = "";
                foreach (GamePlayMessage message in gameInfo.messages)
                {
                    if (message.messageData != null)
                    {
                        bool addingmessage = false;

                        bool playerMessage = false;
                        foreach (GamePlayMessageData content in message.messageData)
                        {
                            if (content.argType == "player" || addingmessage || true)
                            {
                                addingmessage = true;
                                bool defaultFormatting = true;
                                if (content.argType != null)
                                {
                                    if (content.argType.Contains("Player"))
                                    {
                                        defaultFormatting = false;
                                        chatDisplay.text += "<#c4e1f5><b>" + content.name + "</b>";
                                        chatDisplay.text += content.stringContent + "</color>";
                                    }
                                    else if (content.argType.Contains("card"))
                                    {
                                        defaultFormatting = false;
                                        chatDisplay.text += "<#aeebbe><b>" + content.name + "</b>";
                                        chatDisplay.text += content.stringContent + "</color>";
                                    }
                                    if (content.argType.Contains("player"))
                                    {
                                        playerMessage = true;
                                        defaultFormatting = false;
                                        chatDisplay.text += "<font=\"LiberationSans SDF - Fallback\"><mark color=\"#ebebeb\" padding=\"10, 10, 10, 10\"><#331313><b>" + content.name + "</b>";
                                        chatDisplay.text += content.stringContent + "</color><#000000>";
                                    }
                                }
                                if (defaultFormatting)
                                {
                                    chatDisplay.text += "<b>" + content.name + "</b>";
                                    chatDisplay.text += content.stringContent;
                                }
                            }
                        }
                        if (playerMessage)
                        {
                            chatDisplay.text += "</color></mark></font>";
                        }
                        if (addingmessage)
                        {
                            chatDisplay.text += "\n\n";
                        }
                    }
                }
                Canvas.ForceUpdateCanvases();
                if (gameInfo.messages.Count > oldMessages.Count)
                {
                    chatScroll.verticalNormalizedPosition = 0;
                }
                oldMessages = gameInfo.messages;
            }
            else if (newGame)
            {
                chatDisplay.text = "";
            }

            

            selectDeckButton.SetActive(gameInfo.gameFormat != "coaloff");
            myDecksTab.SetActive(gameInfo.gameFormat == "constructed");
            firstAdventureTab.SetActive(gameInfo.gameFormat == "constructed" || gameInfo.gameFormat == "firstadventure");
            preconTab.SetActive(gameInfo.gameFormat == "constructed" || gameInfo.gameFormat == "precon");
            adventurePartyTab.SetActive(gameInfo.gameFormat == "constructed" || gameInfo.gameFormat == "aparty");
            buildingBasicsTab.SetActive(gameInfo.gameFormat == "constructed");

            List<string> acceptableTabs = new List<string>();
            if (myDecksTab.activeSelf) { acceptableTabs.Add("My Decks"); }
            if (firstAdventureTab.activeSelf) { acceptableTabs.Add("First Adventure"); }
            if (preconTab.activeSelf) { acceptableTabs.Add("Pre-cons"); }
            if (adventurePartyTab.activeSelf) { acceptableTabs.Add("Adventuring Party"); }
            if (buildingBasicsTab.activeSelf) { acceptableTabs.Add("Building Basics"); }

            if (acceptableTabs.Count > 0)
            {
                if (!acceptableTabs.Contains(DeckSelectionManager.instance.currentDeckTab))
                {
                    DeckSelectionManager.instance.currentDeckTab = acceptableTabs[0];
                }
            }

            foreach (Player player in allPlayersInGame)
            {
                if (player.owner)
                {
                    if (player.deck.selected)
                    {
                        player1DeckSelectedText.text = "Deck Selected";
                    }
                    else
                    {
                        player1DeckSelectedText.text = "Deck Not Selected";
                    }
                }
                else
                {
                    if (player.deck.selected)
                    {
                        player2DeckSelectedText.text = "Deck Selected";
                    }
                    else
                    {
                        player2DeckSelectedText.text = "Deck Not Selected";
                    }
                }
            }

            if (spectator)
            {
                selectDeckButton.SetActive(false);
            }
        }
    }
    public void JoinGame()
    {
        AshtekiSocket.instance.JoinGameTrigger(gameInfo);
    }
    public void SpecGame()
    {
        AshtekiSocket.instance.SpectateGameTrigger(gameInfo);
    }
    public void StartGame()
    {
        AshtekiSocket.instance.StartGameTrigger(gameInfo);
    }
}
