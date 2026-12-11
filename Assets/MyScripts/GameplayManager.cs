using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;
using SocketIOClient.Newtonsoft.Json;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;

public class GameplayManager : MonoBehaviour
{
    public List<ZoneDisplay> allZoneDisplays = new List<ZoneDisplay>();
    public List<MMPileDetection> pileDetections = new List<MMPileDetection>();

    public GameObject gamePlayUI;
    public static GameplayManager instance;

    public GameplayPlayerDisplay thisPlayer;
    public GameplayPlayerDisplay opponentPlayer;

    public TMP_Text chatDisplay;
    public ScrollRect chatScroll;
    public Image cardPreviewDisplayImage;
    public GameObject cardPreviewDisplay;

    public GamePlayPlayer localUser;
    public GamePlayPlayer remoteUser;

    public RootGamePlay oldData;
    public RootGamePlay latestData;
    public WinScreen winScreen;

    public GameObject firstPlayerToken;

    public List<GamePlayMessage> oldMessages = new List<GamePlayMessage>();

    public GameObject cardPlayedAnimation;
    public Image cardPlayedAnimationImage;

    public RectTransform dragPlayYTarget;

    public GamePlayCard fastPlayCard;
    public GamePlayDie fastPlayDie;
    public bool tryToFastPlay;

    public PromptDisplay prompt;

    public List<string> cardJustPlayedThisDataSet = new List<string>();

    public CardDisplay potentialCardPlaying;
    public CardDisplay focusedCard;
    public CardDisplay cardJustPlayed;

    public RectTransform focusedFacePos;

    public bool spectating;
    public GamePlayPlayer spectatingPrimaryPlayer;
    public bool manualMode;
    public GameObject manualModeOn;
    public GameObject manualModeMenu;

    public Transform manualModeButtonsLayout;
    public GameObject manualModeButtonPrefab;
    public List<MMCommandButton> commandButtons = new List<MMCommandButton>();
    public TMPro.TextMeshProUGUI manualModeTitle;

    public GamePlayCard manualModeCard;
    public GamePlayDie manualModeDie;

    public ClockDisplay globalClock;

    public ZoneDisplay currentManualModeDragZone;
    public string currentManualModeDragPile;
    public CardDisplay cardDragged;

    public List<DiceTrayDisplay> diceTrays = new List<DiceTrayDisplay>();

    public void TryToFastPlayCard(GamePlayCard newFastPlayCard)
    {
        fastPlayCard = newFastPlayCard;
        tryToFastPlay = true;
    }
    public void TryToFastPlayDie(GamePlayDie newFastPlayDie)
    {
        fastPlayDie = newFastPlayDie;
        tryToFastPlay = true;
    }

    public void Awake()
    {
        instance = this;
    }

    public void ResetManager()
    {
        latestData = null;
        oldData = null;
    }


    // Start is called before the first frame update
    public void UpdateGame(RootGamePlay newGameData)
    {

        if (newGameData.useGameTimeLimit)
        {
            Debug.Log(newGameData.gameTimeLimitStartedAt);
            
            if (newGameData.gameTimeLimitStartedAt != null)
            {
                Debug.Log(newGameData.gameTimeLimit.intArg);
                globalClock.UpdateClock(newGameData.gameTimeLimitStartedAt, newGameData.gameTimeLimit.intArg);
            }
            else
            {
                globalClock.UpdateClock(false);
            }
        }
        else
        {
            globalClock.UpdateClock(false);
        }
        manualMode = newGameData.manualMode;
        manualModeOn.SetActive(manualMode);
        if (!manualMode)
        {
            manualModeMenu.SetActive(false);
        }

        List<GamePlayPlayer> allPlayersInGame = newGameData.players.Values.ToList();
        spectating = false;
        spectatingPrimaryPlayer = null;
        foreach (GamePlayPlayer spec in newGameData.spectators)
        {
            if (spec.name == AshtekiAPIManager.instance.userLoggedIn.username)
            {
                spectatingPrimaryPlayer = allPlayersInGame[0];
                spectating = true;
            }
        }

        oldData = latestData;
        latestData = newGameData;
        GameCreatorUI.instance.HideGameCreation();
        GameManagementUI.instance.HideBar();
        //AllGamesLobby.instance.HideAllPreviews();
        gamePlayUI.SetActive(true);

        //Chat first so that play card animations are first.
        chatDisplay.text = "";
        int startingIndex = newGameData.messages.Count - 100;
        if (startingIndex < 0)
        {
            startingIndex = 0;
        }
        for (int i = startingIndex; i < newGameData.messages.Count; i++)
        {
            GamePlayMessage message = newGameData.messages[i];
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
        //Now check new messages for new animations unless first game update
        if (oldData != null)
        {
            for (int i = oldMessages.Count; i < newGameData.messages.Count; i++)
            {
                bool playedCard = false;
                bool usedCard = false;
                foreach (GamePlayMessageData data in newGameData.messages[i].messageData)
                {
                    if (playedCard || usedCard)
                    {
                        if (data.argType == "card")
                        {
                            if (playedCard)
                            {
                                cardJustPlayedThisDataSet.Add(data.name);
                            }
                            AnimationHandler.instance.CardPlayedAnimation(data.imageStub);
                            playedCard = false;
                        }
                    }

                    if (data.stringContent == " plays ")
                    {
                        playedCard = true;
                    }
                    else if (data.stringContent == " uses ")
                    {
                        usedCard = true;
                    }
                }

            }
        }


        foreach (GamePlayPlayer player in allPlayersInGame)
        {
            if (player.name == AshtekiAPIManager.instance.userLoggedIn.username)
            {
                if (player.promptState != null)
                {
                    prompt.UpdateDisplay(player.promptState, player.user);
                }
            }
        }

        Canvas.ForceUpdateCanvases();
        if (newGameData.messages.Count > oldMessages.Count)
        {
            chatScroll.verticalNormalizedPosition = 0;
        }
        oldMessages = newGameData.messages;

        foreach (GamePlayPlayer player in allPlayersInGame)
        {
            bool primaryPlayerSpec = false;
            if (spectating)
            {
                primaryPlayerSpec = player.name == spectatingPrimaryPlayer.user.username;
            }
            if (player.name == AshtekiAPIManager.instance.userLoggedIn.username || primaryPlayerSpec)
            {
                localUser = player;
                thisPlayer.UpdateGameState(player, player.user);
                if (player.firstPlayer)
                {
                    firstPlayerToken.transform.localScale = new Vector3(1, -1, 1);
                }
                // Debug.Log("Found this player in game");
            }
            else
            {
                remoteUser = player;
                opponentPlayer.UpdateGameState(player, player.user);
                if (player.firstPlayer)
                {
                    firstPlayerToken.transform.localScale = new Vector3(1, 1, 1);
                }
                //Debug.Log("Found other player in game");
            }
        }

        thisPlayer.UpdateSpacingFromContentWidth();
        opponentPlayer.UpdateSpacingFromContentWidth();
        if (newGameData.attack != null)
        {
            List<GamePlayBattle> battles = newGameData.attack.battles;
            battles.Reverse();

            foreach (GamePlayBattle battle in battles)
            {
                CardDisplay attacker = null;
                float specialAttackerWidth = 0;
                if (battle.attacker != null)
                {
                    attacker = FindCard(battle.attacker);
                    //Debug.Log("Found Card: " + attacker);
                    if (attacker != null)
                    {
                        attacker.transform.SetAsFirstSibling();
                        attacker.DisplayAttacking();
                        specialAttackerWidth = attacker.thisRect.sizeDelta.x;
                    }
                }

                bool guardedOrBlocked = false;
                if (battle.guard != null)
                {
                    if (battle.guard != "")
                    {
                        CardDisplay guarder = FindCard(battle.guard);
                        //Debug.Log("Found Card: " + attacker);
                        if (guarder != null)
                        {
                            float specialGuardWidth = guarder.thisRect.sizeDelta.x;
                            if (specialGuardWidth > specialAttackerWidth)
                            {
                                if (attacker != null && guarder.thisCardInfo.type != "Phoenixborn")
                                {
                                    attacker.thisRect.sizeDelta = new Vector2(specialGuardWidth, attacker.thisRect.sizeDelta.y);
                                    attacker.visualContainer.sizeDelta = new Vector2(specialGuardWidth, attacker.visualContainer.sizeDelta.y);
                                }
                            }

                            if (guarder.thisCardInfo.type == "Phoenixborn")
                            {
                                AddAttackOpening(guarder, specialAttackerWidth);
                            }
                            else
                            {
                                guarder.transform.SetAsFirstSibling();
                            }
                            guarder.DisplayDefending(specialAttackerWidth);
                        }
                        guardedOrBlocked = true;
                    }
                }


                if (battle.target != null && !guardedOrBlocked)
                {

                    CardDisplay target = FindCard(battle.target);
                    float specialTargetWidth = target.thisRect.sizeDelta.x;
                    if (specialTargetWidth > specialAttackerWidth)
                    {
                        if (attacker != null && target.thisCardInfo.type != "Phoenixborn")
                        {
                            attacker.thisRect.sizeDelta = new Vector2(specialTargetWidth, attacker.thisRect.sizeDelta.y);
                            attacker.visualContainer.sizeDelta = new Vector2(specialTargetWidth, attacker.visualContainer.sizeDelta.y);
                        }
                    }

                    //Debug.Log("Found Card: " + target);
                    if (target != null)
                    {
                        if (target.thisCardInfo.type == "Phoenixborn")
                        {
                            AddAttackOpening(target, specialAttackerWidth);
                        }
                        else
                        {
                            target.transform.SetAsFirstSibling();
                        }
                        target.DisplayDefending(specialAttackerWidth);
                    }
                }
            }
        }
        thisPlayer.UpdateSpacingAfterBattleVisuals();
        opponentPlayer.UpdateSpacingAfterBattleVisuals();

        if (newGameData.winner != "" && newGameData.winner != null)
        {
            CardDisplay winnerPB = null;
            if (newGameData.winner == thisPlayer.thisUser.username)
            {
                winnerPB = thisPlayer.displayParent.pb;
            }
            else
            {
                winnerPB = opponentPlayer.displayParent.pb;
            }
            winScreen.ShowWinner(newGameData.winner, winnerPB);
        }
        else
        {
            winScreen.ShowWinner("", null);
        }

        prompt.TryToFastPlay();
    }

    public void PopulateManualModeMenu(CardDisplay manualCard, string menu)
    {
        Debug.Log("Attempting Manual Mode on: "+ manualCard.thisCardInfo.name);
        manualModeDie = null;
        manualModeCard = manualCard.thisCardInfo;
        manualModeTitle.text = manualCard.thisCardInfo.name;
        PopulateManualModeMenu(manualCard.thisCardInfo.menu, menu);

    }

    public void PopulateManualModeMenu(DiceDisplay manualDice, string menu)
    {
        Debug.Log("Attempting Manual Mode on: " + manualDice.thisDiceInfo.level+" "+manualDice.thisDiceInfo.magic);
        manualModeDie = manualDice.thisDiceInfo;
        manualModeCard = null;
        manualModeTitle.text = manualDice.thisDiceInfo.level + " " + manualDice.thisDiceInfo.magic;
        PopulateManualModeMenu(manualDice.thisDiceInfo.menu, menu);

    }

    public void PopulateManualModeMenu(List<ManualCommand> manualCommands, string menu)
    {
        if (manualCommands != null)
        {
            HidePreviewCard();

            foreach (MMCommandButton button in commandButtons)
            {
                Destroy(button.gameObject);
            }
            commandButtons.Clear();

            manualModeMenu.SetActive(true);

            List<ManualCommand> newCommands = new List<ManualCommand>();
            foreach (ManualCommand command in manualCommands)
            {
                if (command.menu == menu)
                {
                    newCommands.Add(command);
                }
            }
            for (int i = 0; i < newCommands.Count; i++)
            {
                GameObject newButton = Instantiate(manualModeButtonPrefab, manualModeButtonsLayout);
                MMCommandButton newScript = newButton.GetComponent<MMCommandButton>();
                newScript.text.text = newCommands[i].text;
                newScript.command = newCommands[i];
                commandButtons.Add(newScript);
            }
        }
        else
        {
            manualModeMenu.SetActive(false);
        }
    }

    public void ManualModeCommandClicked(ManualCommand commandClicked)
    {
        List<ManualCommand> commands = new List<ManualCommand>();
        if (manualModeCard != null)
        {
            commands = manualModeCard.menu;
        }

        bool openMenu = false;
        foreach (ManualCommand command in commands)
        {
            if (command.menu == commandClicked.command)
            {
                openMenu = true;
                break;
            }
        }
        if (openMenu)
        {
            PopulateManualModeMenu(commands, commandClicked.command);
        }
        else
        {
            if (manualModeCard != null)
            {
                AshtekiSocket.instance.CardMenuItemClicked(manualModeCard, commandClicked);
            }
            else if (manualModeDie != null)
            {
                AshtekiSocket.instance.DieMenuItemClicked(manualModeDie, commandClicked);
            }
        }
    }

    public void Clicked(object objectClicked)
    {
        if (objectClicked == null)
        {
            manualModeMenu.SetActive(false);
        }
        HidePileContents();
        UnZoomDice();
    }


    public void UnZoomDice()
    {
        foreach (DiceTrayDisplay tray in diceTrays)
        {
            tray.UnZoom();
        }
    }

    public void SendChatMessage(string message)
    {
        if (message != "")
        {
            AshtekiSocket.instance.SendChatMessageTrigger(message);
        }
    }

    public GamePlayCardData GetCardData(GamePlayCard card)
    {
       
        foreach (GamePlayCardData cardData in AshesLiveAPI.instance.allCardsData)
        {

            if (cardData.name == card.name)
            {
                return cardData;
            }

        }
        return null;
    }

    public void AddAttackOpening(CardDisplay target, float specialAttackerWidth)
    {
        if (target.user.username == localUser.user.username)
        {
            thisPlayer.displayParent.battlefieldDisplay.AddFakeBlocker(specialAttackerWidth);
        }
        else
        {
            opponentPlayer.displayParent.battlefieldDisplay.AddFakeBlocker(specialAttackerWidth);
        }
    }

    public void SwitchManualMode()
    {
        AshtekiSocket.instance.ToggleManualMode();
    }



    public CardDisplay FindCard(string cardUuid)
    {
        CardDisplay foundCard = null;
        foundCard = FindCardInPlayer(thisPlayer.displayParent, cardUuid);
        if (foundCard == null)
        {
            foundCard = FindCardInPlayer(opponentPlayer.displayParent, cardUuid);
        }
        return foundCard;
    }
    public ZoneDisplay FindZoneDisplayFromData(GamePlayCard card, User cardUser)
    {
        ZoneDisplay foundZone = null;
        foundZone = FindZoneDisplayFromData(thisPlayer.displayParent, card, cardUser);
        if (foundZone == null)
        {
            foundZone = FindZoneDisplayFromData(opponentPlayer.displayParent, card, cardUser);
        }
        return foundZone;
    }

    public ZoneDisplay FindZoneDisplayFromString(string zoneName)
    {
        ZoneDisplay foundZone = null;
        if (zoneName.Contains("remote"))
        {
            foundZone = FindZoneDisplayFromString(opponentPlayer.displayParent, zoneName);
        }
        else
        {
            foundZone = FindZoneDisplayFromString(thisPlayer.displayParent, zoneName);
        }
        return foundZone;
    }

    public ZoneDisplay FindZoneDisplayFromString(PlayDisplayParent displayParent, string zoneName)
    {
        ZoneDisplay foundZone = null;
        if (zoneName.Contains("deck"))
        {
            foundZone = displayParent.deckDisplay;
        }
        else if (zoneName.Contains("hand"))
        {
            foundZone = displayParent.handDisplay;
        }
        else if (zoneName.Contains("spellboard"))
        {
            foundZone = displayParent.spellboardDisplay;
        }
        else if (zoneName.Contains("play area"))
        {
            foundZone = displayParent.battlefieldDisplay;
        }
        else if (zoneName.Contains("archives"))
        {
            foundZone = displayParent.conjurationsDisplay;
        }
        else if (zoneName.Contains("discard"))
        {
            foundZone = displayParent.discardDisplay;
        }

        return foundZone;
    }

    public ZoneDisplay FindZoneDisplayFromData(PlayDisplayParent displayParent, GamePlayCard card, User cardUser)
    {
        ZoneDisplay foundZone = null;
        List<ZoneDisplay> allZoneDisplays = new List<ZoneDisplay>();
        allZoneDisplays.Add(displayParent.conjurationsDisplay);
        allZoneDisplays.Add(displayParent.battlefieldDisplay);
        allZoneDisplays.Add(displayParent.handDisplay);
        allZoneDisplays.Add(displayParent.discardDisplay);
        allZoneDisplays.Add(displayParent.spellboardDisplay);
        allZoneDisplays.Add(displayParent.deckDisplay);
        foreach (ZoneDisplay zone in allZoneDisplays)
        {
            if (zone.user != null)
            {
                if (zone.nameID == card.location && zone.user.username == cardUser.username)
                {
                    foundZone = zone;
                    break;
                }
            }
        }

        return foundZone;
    }


    public GamePlayCard FindCardInData(string cardUuid, out User user)
    {
        GamePlayCard foundCard = null;
        foundCard = FindCardInData(latestData,cardUuid, out user);

        return foundCard;
    }
    public GamePlayCard FindCardInOldData(string cardUuid, out User user)
    {
        GamePlayCard foundCard = null;
        user = null;
        if (oldData != null)
        {
            foundCard = FindCardInData(oldData, cardUuid, out user);
        }
        return foundCard;
    }

    public GamePlayCard FindCardInData(RootGamePlay data, string cardUuid, out User user)
    {
        GamePlayCard foundCard = null;
        user = null;
        List<GamePlayPlayer> allPlayersInGame = data.players.Values.ToList();
        foreach (GamePlayPlayer player in allPlayersInGame)
        {
            foundCard = FindCardInData(player, cardUuid);
            if (foundCard != null)
            {
                user = player.user;
                break;
            }
        }

        return foundCard;
    }

    public GamePlayCard FindCardInData(GamePlayPlayer data, string cardUuid)
    {
        GamePlayCard foundCard = null;
        List<List<GamePlayCard>> allPilesInPlayer = new List<List<GamePlayCard>>();
        allPilesInPlayer.Add(data.cardPiles.archives);
        allPilesInPlayer.Add(data.cardPiles.cardsInPlay);
        allPilesInPlayer.Add(data.cardPiles.hand);
        allPilesInPlayer.Add(data.cardPiles.purged);
        allPilesInPlayer.Add(data.cardPiles.spells);
        allPilesInPlayer.Add(data.cardPiles.deck);
        allPilesInPlayer.Add(data.cardPiles.discard);

        foreach (List<GamePlayCard> pile in allPilesInPlayer)
        {
            foundCard = FindCardInData(pile, cardUuid);
            if (foundCard != null)
            {
                break;
            }
        }

        return foundCard;
    }

    public GamePlayCard FindCardInData(List<GamePlayCard> data, string cardUuid)
    {
        GamePlayCard foundCard = null;
        if (data != null)
        {
            foreach (GamePlayCard card in data)
            {
                if (card.uuid == cardUuid)
                {
                    foundCard = card;
                    break;
                }
            }
        }

        return foundCard;
    }

    public CardDisplay FindCardInPlayer(PlayDisplayParent player ,string cardUuid)
    {
        CardDisplay foundCard = FindCardInZone(player.battlefieldDisplay.cardDisplays, cardUuid);
        if (foundCard == null)
        {
            foundCard = FindCardInZone(player.handDisplay.cardDisplays, cardUuid);
        }
        if (foundCard == null)
        {
            foundCard = FindCardInZone(player.spellboardDisplay.cardDisplays, cardUuid);
        }
        if (foundCard == null)
        {
            foundCard = FindCardInZone(player.deckDisplay.cardDisplays, cardUuid);
        }
        if (foundCard == null)
        {
            foundCard = FindCardInZone(player.discardDisplay.cardDisplays, cardUuid);
        }
        if (foundCard == null)
        {
            foundCard = FindCardInZone(player.conjurationsDisplay.cardDisplays, cardUuid);
        }
        if (foundCard == null)
        {
            if (player.pb.thisCardInfo.uuid == cardUuid)
            {
                return player.pb;
            }
        }
        return foundCard;
    }

    public CardDisplay FindCardInZone(List<CardDisplay> cards, string cardUuid)
    {
        foreach (CardDisplay card in cards)
        {
            if (card.thisCardInfo != null)
            {
                if (card.thisCardInfo.uuid == cardUuid)
                {
                    return card;
                }
            }
        }
        return null;
    }

    public void HidePileContents()
    {
        thisPlayer.HidePileContents();
        opponentPlayer.HidePileContents();
    }

    public void PreviewCard(GamePlayCard cardInfo, Sprite artImage)
    {
        if (cardInfo != null)
        {
            if (artImage != null)
            {
                if (!cardInfo.facedown)
                {
                    cardPreviewDisplay.SetActive(true);
                    cardPreviewDisplayImage.sprite = artImage;
                }

            }
        }
    }

    public void PreviewCardStub(string stub)
    {
        StartCoroutine(PreviewCardWithPotensialLoading(stub));
    }
    IEnumerator PreviewCardWithPotensialLoading(string stub)
    {
        cardPreviewDisplay.SetActive(false);
        cardPreviewDisplayImage.sprite = null;
        AshesLiveAPI.instance.SetSpriteFromStub(cardPreviewDisplayImage, stub); 
        yield return new WaitUntil(() => cardPreviewDisplayImage.sprite != null);
        cardPreviewDisplay.SetActive(true);
    }

    public void HidePreviewCard()
    {
        cardPreviewDisplay.SetActive(false);
    }
}

public class GamePlayActions
{
    public bool main { get; set; }
    public int side { get; set; }
}

public class GamePlayPlayer
{
    public GamePlayCardPiles cardPiles { get; set; }
    public bool disconnected { get; set; }
    public bool activePlayer { get; set; }
    public int gamesPlayed { get; set; }
    public string avatar { get; set; }
    public string id { get; set; }
    public bool left { get; set; }
    public string name { get; set; }
    public int numDeckCards { get; set; }
    public OptionSettings optionSettings { get; set; }
    public GamePlayStats stats { get; set; }
    public GamePlayTimerSettings timerSettings { get; set; }
    public User user { get; set; }
    public GamePlayDeckData deckData { get; set; }
    public int wins { get; set; }
    public List<GamePlayDie> dice { get; set; }
    public List<object> diceCounts { get; set; }
    public GamePlayActions actions { get; set; }
    public int limitedPlayed { get; set; }
    public GamePlayCard phoenixborn { get; set; }
    public object ultimate { get; set; }
    public bool firstPlayer { get; set; }
    public List<object> firstFive { get; set; }
    public List<object> diceHistory { get; set; }
    public GamePlayPromptState promptState { get; set; }
    public bool selectCard { get; set; }
    public bool selectDie { get; set; }
    public bool selectOrder { get; set; }

    [JsonProperty("menuTitle")]
    [JsonConverter(typeof(MenuTitleConverter))]
    public MenuTitle menuTitle { get; set; }
    public string promptTitle { get; set; }
    public List<GamePlayButton> buttons { get; set; }
    public List<object> controls { get; set; }
    public List<object> diceReq { get; set; }
    public bool canSelectDeck { get; set; }
    public bool showAlert { get; set; }
    public bool connected { get; set; }

    public GamePlayClock clock { get; set; }
}

public class GamePlayClock
{
    public string mode;
    public float timeLeft;
    public int stateId;
    public float mainTime;
    public string name;
    public bool paused;
}


public class GamePlayButton
{
    public string text { get; set; }

    [JsonProperty("arg")]
    [JsonConverter(typeof(StringOrIntArgCoverter))]
    public StringOrIntArg arg { get; set; }
    public string @class { get; set; }
    public string command { get; set; }
    public string uuid { get; set; }

    public string method { get; set; }

    public bool disabled;

    public bool timer;

    public GamePlayCard card;
}
public class StringOrIntArg
{
    public string stringArg;
    public int intArg;
}

public class NullOrIntArg
{
    public int intArg;
}

public class CostsArg
{
    public List<CostArg> costs = new List<CostArg>();
}

public class CostArg
{
    public List<string> costStrings = new List<string>();
}

class StringOrIntArgCoverter : JsonConverter
{
    public override bool CanConvert(Type objectType)
    {
        return (objectType == typeof(StringOrIntArg));
    }

    public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
    {
        JToken token = JToken.Load(reader);
        StringOrIntArg data = new StringOrIntArg();
        if (token.Type == JTokenType.String)
        {
            data.stringArg = token.ToString();
        }
        else if (token.Type == JTokenType.Integer)
        {
            data.intArg = token.ToObject<int>();
        }
        return data;
    }

    public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
    {
        serializer.Serialize(writer, value);
    }
}

class NullOrIntArgConverter : JsonConverter
{
    public override bool CanConvert(Type objectType)
    {
        return (objectType == typeof(NullOrIntArgConverter));
    }

    public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
    {
        JToken token = JToken.Load(reader);
        NullOrIntArg data = new NullOrIntArg();
        if (token.Type == JTokenType.Integer)
        {
            data.intArg = token.ToObject<int>();
        }
        return data;
    }

    public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
    {
        serializer.Serialize(writer, value);
    }
}

class CostCoverter : JsonConverter
{
    public override bool CanConvert(Type objectType)
    {
        return (objectType == typeof(CostsArg));
    }

    public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
    {
        JToken token = JToken.Load(reader);
        CostsArg data = new CostsArg();
        if (token.Type == JTokenType.Array)
        {
            JToken[] tokens = token.ToArray();
            foreach (JToken costToken in tokens)
            {
                CostArg costArg = new CostArg();
                if (costToken.Type ==  JTokenType.String)
                {
                    costArg.costStrings.Add(costToken.ToString());
                }
                if (costToken.Type == JTokenType.Array)
                {
                    JToken[] parralelCostTokens = costToken.ToArray();
                    foreach (JToken pToken in parralelCostTokens)
                    {
                        costArg.costStrings.Add(pToken.ToString());
                    }
                }
                data.costs.Add(costArg);
            }
        }
        return data;
    }

    public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
    {
        serializer.Serialize(writer, value);
    }
}


public class GamePlayCardPiles
{
    public List<GamePlayCard> archives { get; set; }
    public List<GamePlayCard> cardsInPlay { get; set; }
    public List<GamePlayCard> discard { get; set; }
    public List<GamePlayCard> hand { get; set; }
    public List<GamePlayCard> purged { get; set; }
    public List<GamePlayCard> spells { get; set; }
    public List<GamePlayCard> deck { get; set; }
}

public class GamePlayConjuration
{
    public string name { get; set; }
    public string stub { get; set; }
}

public class GamePlayCard
{
    public string id { get; set; }
    public int index { get; set; }
    public string imageStub { get; set; }
    public bool canPlay { get; set; }
    public List<GamePlayCard> childCards { get; set; }
    public bool controlled { get; set; }
    public bool exhausted { get; set; }
    public bool facedown { get; set; }
    public string location { get; set; }
    public string name { get; set; }
    public string cardSlot { get; set; }
    public string label { get; set; }
    public string type { get; set; }
    public List<GamePlayCard> upgrades { get; set; }
    public List<GamePlayDie> dieUpgrades { get; set; }
    public Dictionary<string,int> tokens { get; set; }
    public Dictionary<string, int> flags { get; set; }
    public List<object> acquiredEffects { get; set; }
    public int armor { get; set; }
    public int life { get; set; }
    public bool guarded { get; set; }
    public string uuid { get; set; }
    public bool isAttacker { get; set; }
    public bool isDefender { get; set; }
    public bool isConjuration { get; set; }
    public List<object> conjurations { get; set; }
    public bool selected { get; set; }
    public bool selectable { get; set; }
    public bool unselectable { get; set; }

    public List<ManualCommand> menu { get; set; }
}

public class ManualCommand
{
    public string command { get; set; }
    public string text { get; set; }
    public string menu { get; set; }

}

public class GamePlayDeckData //This is actually different data for refrence like effects and costs ect
{
    public List<GamePlayCardInDeckData> cards { get; set; }
    public List<GamePlayCardData> phoenixborn { get; set; }
    public List<GamePlayDicepool> dicepool { get; set; }
    public string name { get; set; }
    public GamePlayStatus status { get; set; }
    public bool selected { get; set; }
}

public class GamePlayCardInDeckData
{
    public int count;
    public GamePlayCardData card;

}

public class GamePlayCardData
{
    public string _id;
    public string name;
    public string stub;
    public string type;
    public string text;

    [JsonProperty("attack")]
    [JsonConverter(typeof(StringOrIntArgCoverter))]
    public StringOrIntArg attack;
    [JsonProperty("life")]
    [JsonConverter(typeof(StringOrIntArgCoverter))]
    public StringOrIntArg life;
    [JsonProperty("recover")]
    [JsonConverter(typeof(StringOrIntArgCoverter))]
    public StringOrIntArg recover;

    [JsonProperty("battlefield")]
    [JsonConverter(typeof(StringOrIntArgCoverter))]
    public StringOrIntArg battlefield;

    [JsonProperty("spellboard")]
    [JsonConverter(typeof(StringOrIntArgCoverter))]
    public StringOrIntArg spellboard;


    [JsonProperty("cost")]
    [JsonConverter(typeof(CostCoverter))]
    public CostsArg cost;
}



public class GamePlayDicepool
{
    public string magic { get; set; }
    public int count { get; set; }
}

public class GamePlayDie
{
    public string id { get; set; }
    public string uuid { get; set; }
    public string magic { get; set; }
    public string level { get; set; }
    public string location { get; set; }
    public bool exhausted { get; set; }
    public bool canPlay { get; set; }
    public bool selected { get; set; }
    public bool selectable { get; set; }
    public bool unselectable { get; set; }
    public List<ManualCommand> menu { get; set; }
}


public class GamePlayHand
{
    public string controller { get; set; }
    public string location { get; set; }
    public bool facedown { get; set; }
    public string uuid { get; set; }
    public bool isConjuration { get; set; }
    public bool selected { get; set; }
    public bool selectable { get; set; }
    public bool unselectable { get; set; }
}

public class GamePlayKeys
{
    public bool red { get; set; }
    public bool blue { get; set; }
    public bool yellow { get; set; }
}

public class GamePlayMagicCost
{
    public int basic { get; set; }
}



public class GamePlayOptionSettings
{
    public bool orderForcedAbilities { get; set; }
    public bool confirmOneClick { get; set; }
    public bool leftMode { get; set; }
    public bool compactLayout { get; set; }
    public int bluffTimer { get; set; }
    public int alertTimer { get; set; }
    public bool alwaysGroupTactics { get; set; }
}

public class GamePlayPromptState
{
    public bool selectCard { get; set; }
    public bool selectDie { get; set; }
    public bool selectOrder { get; set; }

    [JsonProperty("menuTitle")]
    [JsonConverter(typeof(MenuTitleConverter))]
    public MenuTitle menuTitle { get; set; }
    public string promptTitle { get; set; }
    public List<GamePlayButton> buttons { get; set; }

    public List<PromptControl> controls { get; set; }

    [JsonProperty("diceReq")]
    [JsonConverter(typeof(DiceReqConverter))]
    public List<DiceRequirment> diceReq { get; set; }
    public bool canSelectDeck { get; set; }
    public bool showAlert { get; set; }
}

public class DiceRequirment
{
    public string level { get; set; }
    public string magic { get; set; }
    [JsonProperty("count")]
    [JsonConverter(typeof(NullOrIntArgConverter))]
    public NullOrIntArg count { get; set; }
}

public class DiceReqConverter : JsonConverter
{
    public override bool CanConvert(Type objectType)
    {
        return (objectType == typeof(List<DiceRequirment>));
    }

    public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
    {
        JToken token = JToken.Load(reader);
        List<DiceRequirment> reqList = new List<DiceRequirment>();
        if (token.Type == JTokenType.Array)
        {
            JToken[] tokens = token.ToArray();
            foreach (JToken elementToken in tokens)
            {
                if (elementToken.Type == JTokenType.Object)
                {
                    reqList.Add(elementToken.ToObject<DiceRequirment>());
                }
                else if (elementToken.Type == JTokenType.Array)
                {
                    JToken[] subtokens = elementToken.ToArray();
                    foreach (JToken subToken in subtokens)
                    {
                        if (subToken.Type == JTokenType.Object)
                        {
                            reqList.Add(subToken.ToObject<DiceRequirment>());
                        }
                    }
                }
            }
        }
        return reqList;
    }

    public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
    {
        serializer.Serialize(writer, value);
    }
}


public class PromptControl
{
    public string type { get; set; }
    public PromptTargetInfo source { get; set; }
    public List<PromptTargetInfo> targets { get; set; }
    public string uuid { get; set; }
}


public class PromptTargetInfo
{
    public string id { get; set; }
    public string imageStub { get; set; }
    public string label { get; set; }
    public string name { get; set; }
    public bool facedown { get; set; }
    public string type { get; set; }
    public string location { get; set; }
    public int index { get; set; }
    public string magic { get; set; }
    public string level { get; set; }
}

/*
public class PromptControlConverter : JsonConverter
{
    public override bool CanConvert(Type objectType)
    {
        return (objectType == typeof(List<PromptControl>));
    }

    public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
    {
        JToken token = JToken.Load(reader);
        List<PromptControl> controlsList = new List<PromptControl>();
        if (token.Type == JTokenType.Object)
        {
            
        }
        else if (token.Type == JTokenType.String)
        {
            //Debug.Log(token);
            data = new MenuTitle
            {
                text = token.ToString()
            };
        }
        return controlsList;
    }

    public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
    {
        serializer.Serialize(writer, value);
    }
}
*/


public class MenuTitle
{
    public string text;
}

class MenuTitleConverter : JsonConverter
{
    public override bool CanConvert(Type objectType)
    {
        return (objectType == typeof(MenuTitle));
    }

    public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
    {
        JToken token = JToken.Load(reader);
        MenuTitle data = null;
        if (token.Type == JTokenType.Object)
        {
            data = token.ToObject<MenuTitle>();
        }
        else if (token.Type == JTokenType.String)
        {
            //Debug.Log(token);
            data = new MenuTitle
            {
                text = token.ToString()           
            };
        }
        return data;
    }

    public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
    {
        serializer.Serialize(writer, value);
    }
}

public class GamePlayRelease
{
    public string name { get; set; }
    public string stub { get; set; }
}

public class TestRoot
{
    public List<GamePlayMessage> messages { get; set; }
}


public class RootGamePlay
{
    public bool cancelPromptUsed { get; set; }
    public List<CardLogData> cardLog { get; set; }
    public string currentPhase { get; set; }
    public string gameFormat { get; set; }
    public bool gamePrivate { get; set; }
    public string id { get; set; }
    public bool manualMode { get; set; }
    public List<GamePlayMessage> messages { get; set; }
    public string name { get; set; }
    public string owner { get; set; }
    public Dictionary<string, GamePlayPlayer> players { get; set; }
    public int round { get; set; }
    public bool showHand { get; set; }
    public bool openHands { get; set; }
    public List<GamePlayPlayer> spectators { get; set; }
    public bool started { get; set; }
    public GamePlayAttack attack { get; set; }
    public bool swap { get; set; }
    public bool useGameTimeLimit { get; set; }
    public object clockType { get; set; }
    public string winner { get; set; }

    public string gameTimeLimitStartedAt { get; set; }

    [JsonProperty("arg")]
    [JsonConverter(typeof(StringOrIntArgCoverter))]
    public StringOrIntArg gameTimeLimit { get; set; }
}

public class GamePlayAttack
{
    public string target;
    public bool isPBAttack;
    public string attackingPlayer;
    public List<GamePlayBattle> battles;
}

public class GamePlayBattle
{ 
    public string attacker;
    public string target;
    public string guard;
    public string counter;
}


public class CardLogData
{
    public string type;
    public CardLogObject obj;
}

public class CardLogObject
{
    public string imageStub;
    public string name;
}



public class GamePlayMessage
{
    public int mid { get; set; }
    public string date { get; set; }
    public string activePlayer { get; set; }

    [JsonProperty("message")]
    [JsonConverter(typeof(GamePlayMessageDataConverter))]
    public List<GamePlayMessageData> messageData { get; set; }
}

public class GamePlayMessageData
{
    public string stringContent { get; set; }
    public string name { get; set; }
    public string argType { get; set; }
    public string imageStub { get; set; }
    public string id { get; set; }

    public string alertType { get; set; }
    public int index { get; set; }

    [JsonProperty("message")]
    [JsonConverter(typeof(GamePlayMessageDataConverter))]
    public List<GamePlayMessageData> messageData { get; set; }
}

public class GamePlayMessageDataAlert
{
    public GamePlayMessageDataAlertContent alert { get; set; }
}
public class GamePlayMessageDataAlertContent
{
    public string type { get; set; }

    [JsonProperty("message")]
    [JsonConverter(typeof(GamePlayMessageDataConverter))]
    public List<GamePlayMessageData> messageData { get; set; }
}

class GamePlayMessageDataConverter : JsonConverter
{
    public override bool CanConvert(Type objectType)
    {
        return (objectType == typeof(List<GamePlayMessageData>));
    }

    public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
    {
        JToken token = JToken.Load(reader);
        List<GamePlayMessageData> dataList = new List<GamePlayMessageData>();
        if (token.Type == JTokenType.Object)
        {
            GamePlayMessageData newData = new GamePlayMessageData();
            GamePlayMessageDataAlert newAlert = token.ToObject<GamePlayMessageDataAlert>();
            newData.alertType = newAlert.alert.type;

            dataList.Add(newData);
            foreach (GamePlayMessageData subMessage in newAlert.alert.messageData)
            {
                dataList.Add(subMessage);
            }
            
            //Add code here for weird alerts
        }
        else if (token.Type == JTokenType.Array)
        {
            JToken[] messageInArray = token.ToArray();

            foreach (JToken tokenMessage in messageInArray)
            {

                if (tokenMessage.Type == JTokenType.String || tokenMessage.Type == JTokenType.Integer)
                {
                    GamePlayMessageData newData = new GamePlayMessageData();
                    newData.stringContent = tokenMessage.ToString();
                    dataList.Add(newData);
                }
                else if (tokenMessage.Type == JTokenType.Object)
                {
                    GamePlayMessageData newData = tokenMessage.ToObject<GamePlayMessageData>();
                    if (newData.messageData != null)
                    {
                        foreach (GamePlayMessageData subMessage in newData.messageData)
                        {
                            dataList.Add(subMessage);
                        }
                    }
                    else
                    {
                        dataList.Add(newData);
                    }
                }
            }
        }
        return dataList;
    }

    public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
    {
        serializer.Serialize(writer, value);
    }
}

public class GamePlaySettings
{
    public string cardSize { get; set; }
    public string background { get; set; }
    public string avatar { get; set; }
    public object customBackground { get; set; }
    public GamePlayOptionSettings optionSettings { get; set; }
}

public class GamePlayStats
{
    public GamePlayKeys keys { get; set; }
}

public class GamePlayStatus
{
    public bool basicRules { get; set; }
    public bool legalToPlay { get; set; }
    public bool hasConjurations { get; set; }
    public bool tenDice { get; set; }
    public bool uniques { get; set; }
    public bool noUnreleasedCards { get; set; }
    public bool officialRole { get; set; }
}

public class GamePlayTimerSettings
{
}

public class GamePlayTokens
{
}

