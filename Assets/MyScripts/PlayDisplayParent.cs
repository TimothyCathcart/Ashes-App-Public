using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayDisplayParent : MonoBehaviour
{
    public TMP_Text usernameText;
    public TMP_Text deckTotalText;
    public TMP_Text conjurationsTotalText;
    public TMP_Text discardTotalText;
    public TMP_Text pbNameText;
    public CardDisplay pb;

    public Transform diceLayoutGroup;
    public GameObject diceDisplayPrefab;

    public List<DiceDisplay> diceDisplays = new List<DiceDisplay>();

    public ZoneDisplay handDisplay;
    public ZoneDisplay battlefieldDisplay;
    public ZoneDisplay spellboardDisplay;

    public ZoneDisplay deckDisplay;
    public ZoneDisplay discardDisplay;
    public ZoneDisplay conjurationsDisplay;

    public GameObject deckContentDisplay;
    public GameObject discardContentDisplay;
    public GameObject conjurationContentDisplay;

    public TMP_Text lifeTotalText;
    public TMP_Text mainActionText;
    public TMP_Text sideActionText;
    public Outline activePlayerOutline;
    public Image reactionUsedImage;

    public Color healthNormal;
    public Color healthWarning;
    public Color healthDanger;

    public GameObject disconnected;

    public Image discardPileTopDiscard;

    public ClockDisplay clockDisplay;

    public void UpdateGameState(GamePlayPlayer playerInfo)
    {

        if (playerInfo.clock != null)
        {
           
            clockDisplay.UpdateClock(playerInfo.clock);
        }
        else
        {
            
            clockDisplay.UpdateClock(false);
        }
        disconnected.SetActive(playerInfo.disconnected);

        int maxLife = playerInfo.phoenixborn.life;
        int totalDamage = 0;
        playerInfo.phoenixborn.tokens.TryGetValue("damage", out totalDamage);
        int healthLeft = maxLife - totalDamage;
        lifeTotalText.text = healthLeft.ToString();
        if (healthLeft <= 5)
        {
            lifeTotalText.color = healthDanger;
        }
        else if (healthLeft <= 10)
        {
            lifeTotalText.color = healthWarning;
        }
        else
        {
            lifeTotalText.color = healthNormal;
        }

        activePlayerOutline.enabled = playerInfo.activePlayer;
        if (playerInfo.actions.main)
        {
            mainActionText.color = Color.white;
        }
        else
        {
            mainActionText.color = Color.grey;
        }
        if (playerInfo.actions.side > 0)
        {
            sideActionText.color = Color.white;
        }
        else
        {
            sideActionText.color = Color.grey;
        }
        if (playerInfo.limitedPlayed < 1)
        {
            reactionUsedImage.color = Color.white;
        }
        else
        {
            reactionUsedImage.color = Color.grey;
        }

        usernameText.text = playerInfo.name;
        deckTotalText.text = "Draw (" + playerInfo.numDeckCards.ToString() + ")";
        conjurationsTotalText.text = "Conjurations (" + playerInfo.cardPiles.archives.Count.ToString() + ")";
        discardTotalText.text = "Discard (" + playerInfo.cardPiles.discard.Count.ToString() + ")";

        if(playerInfo.cardPiles.discard.Count > 0)
        {
            discardPileTopDiscard.color = Color.white;
            AshesLiveAPI.instance.SetSpriteFromStub(discardPileTopDiscard, playerInfo.cardPiles.discard[0].imageStub);
        }
        else
        {
            discardPileTopDiscard.sprite = null;
            discardPileTopDiscard.color = Color.clear;
        }

        pb.UpdateCardVisual(playerInfo.phoenixborn, playerInfo.user, GameplayManager.instance.oldData == null);

        if (pb.upgrades.Count > 0)
        {
            pb.multipleCardBorder.SetActive(true);
            for (int i = 0; i < pb.upgrades.Count; i++)
            {
                if (i != 0)
                {
                    pb.upgrades[i].multipleCardBorder.SetActive(true);
                }
                else
                {
                    pb.upgrades[i].multipleCardBorder.SetActive(false);
                }
            }
        }
        else
        {
            pb.multipleCardBorder.SetActive(false);
        }



        List<DiceDisplay> tempDisplays = new List<DiceDisplay>(diceDisplays);
        foreach (DiceDisplay diceDisplay in tempDisplays)
        {
            bool diceAlreadyThere = false;
            foreach (GamePlayDie die in playerInfo.dice)
            {
                if (die.uuid == diceDisplay.thisDiceInfo.uuid)
                {
                    diceAlreadyThere = true;
                    diceDisplay.UpdateDiceVisual(die, playerInfo.user, false);
                    break;
                }
            }
            if (!diceAlreadyThere)
            {
                diceDisplays.Remove(diceDisplay);
                Destroy(diceDisplay.gameObject);
            }
        }
      
        foreach (GamePlayDie die in playerInfo.dice)
        {
            bool diceAlreadyThere = false;

            foreach (DiceDisplay diceDisplay in diceDisplays)
            {
                if (die.uuid == diceDisplay.thisDiceInfo.uuid)
                {
                    diceAlreadyThere = true;
                    break;
                }
            }
            if (!diceAlreadyThere)
            {
                GameObject newDisplay = Instantiate(diceDisplayPrefab, diceLayoutGroup);
                DiceDisplay diceDisplayScript = newDisplay.GetComponent<DiceDisplay>();
                diceDisplays.Add(diceDisplayScript);
                diceDisplayScript.UpdateDiceVisual(die, playerInfo.user, true);
            }
        }

        handDisplay.UpdateGameState(playerInfo.cardPiles.hand,playerInfo.user);
        battlefieldDisplay.UpdateGameState(playerInfo.cardPiles.cardsInPlay, playerInfo.user);
        spellboardDisplay.UpdateGameState(playerInfo.cardPiles.spells, playerInfo.user);

        deckDisplay.UpdateGameState(playerInfo.cardPiles.deck, playerInfo.user);
        discardDisplay.UpdateGameState(playerInfo.cardPiles.discard, playerInfo.user);
        conjurationsDisplay.UpdateGameState(playerInfo.cardPiles.archives, playerInfo.user);
    }

    public void UpdateSpacingFromContentWidth()
    {
        handDisplay.UpdateSpacingFromContentWidth();
        battlefieldDisplay.UpdateSpacingFromContentWidth();

        float newSpellboardXWidth = spellboardDisplay.defaultContainerWidth;
        foreach (CardDisplay extraCard in pb.upgrades)
        {
            newSpellboardXWidth -= pb.extraWidthFromAttachments;
        }
        spellboardDisplay.layoutGroupRect.sizeDelta = new Vector2(newSpellboardXWidth, spellboardDisplay.layoutGroupRect.sizeDelta.y);
        spellboardDisplay.UpdateSpacingFromContentWidth();
    }
    public void UpdateSpacingAfterBattleVisuals()
    {
        battlefieldDisplay.UpdateSpacingAfterBattleVisuals();
    }
    public void HidePileContents()
    {
        deckContentDisplay.SetActive(false);
        discardContentDisplay.SetActive(false);
        conjurationContentDisplay.SetActive(false);
    }
}
