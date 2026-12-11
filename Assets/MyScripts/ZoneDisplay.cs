using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;


public class ZoneDisplay : MonoBehaviour
{
  

    public Transform cardLayoutGroup;
    public GameObject cardDisplayPrefab;

    public List<CardDisplay> cardDisplays = new List<CardDisplay>();
    public RectTransform layoutGroupRect;
    public float defaultContainerWidth;
    public HorizontalLayoutGroup horizontalZoneLayout;
    public List<GamePlayCard> currentCardInfo;
    public string nameID;
    public User user;

    public Transform cardAnimationSpawnPoint;

    public Image raycastImage;
    public Color defaultBackgroundColor;
    public Color mmDragBackgroundColor;

    public Transform defaultPosition;
    public Transform MMPosition;

    public void Awake()
    {
        defaultBackgroundColor = raycastImage.color;
        defaultContainerWidth = layoutGroupRect.sizeDelta.x;
    }
    public void UpdateGameState(List<GamePlayCard> cardInfo, User newUser)
    {
        user = newUser;
        currentCardInfo = cardInfo;
        List<CardDisplay> tempDisplays = new List<CardDisplay>(cardDisplays);
        foreach (CardDisplay cardDisplay in tempDisplays)
        {
            if (cardDisplay.thisCardInfo != null)
            {
                bool foundCardStillThere = false;
                
                foreach (GamePlayCard card in cardInfo)
                {
                    if (card.uuid == cardDisplay.thisCardInfo.uuid)
                    {
                        bool weirdResananceStyleUpgrade = true;
                        if (card.id == null)
                        {
                            weirdResananceStyleUpgrade = false;
                        }
                        else if (card.cardSlot == card.id.ToLower() || card.cardSlot == null)
                        {
                            weirdResananceStyleUpgrade = false;
                        }
                        if (!weirdResananceStyleUpgrade)
                        {
                            cardDisplay.UpdateCardVisual(card, newUser, false, cardInfo);
                            foundCardStillThere = true; 
                        }
                        break;
                    }
                }

                if (!foundCardStillThere)
                {
                    bool animationDestruction = false;
                    if (cardDisplay.thisCardInfo.location == "play area")
                    {
                        User user = null;
                        GamePlayCard data = GameplayManager.instance.FindCardInData(cardDisplay.thisCardInfo.uuid, out user);
                        if (data != null)
                        {
                            if (data.location == "archives" || data.location == "discard")
                            {
                                animationDestruction = true;
                                if (!cardDisplay.markedForDestuction)
                                {
                                    AnimationHandler.instance.AddDestroyedCardAnimation(this, cardDisplay);
                                }
                            }
                        }   
                    }
                    bool playedFromHandAnimation = false;
                    if (!animationDestruction)
                    {
                        if (cardDisplay.thisCardInfo.location == "hand")
                        {
                            if (GameplayManager.instance.cardJustPlayedThisDataSet.Contains(cardDisplay.thisCardInfo.name))
                            {
                                if (GameplayManager.instance.cardJustPlayed == null)
                                {
                                    cardDisplays.Remove(cardDisplay);
                                    GameplayManager.instance.cardJustPlayed = cardDisplay;
                                    playedFromHandAnimation = true;
                                }
                                //AnimationHandler.instance.AddDestroyedCardAnimation(this, cardDisplay);
                            }
                        }
                    }

                    if (!animationDestruction && !playedFromHandAnimation)
                    {
                        cardDisplays.Remove(cardDisplay);
                        Destroy(cardDisplay.gameObject);
                    }
                    
                }
            }
            else
            {
                cardDisplays.Remove(cardDisplay);
                Destroy(cardDisplay.gameObject);
            }
        }
        if (cardInfo != null)
        {
            foreach (GamePlayCard card in cardInfo)
            {
                bool weirdResananceStyleUpgrade = true;
                if (card.id == null)
                {
                    weirdResananceStyleUpgrade = false;
                }
                else if (card.cardSlot == card.id.ToLower() || card.cardSlot == null)
                {
                    weirdResananceStyleUpgrade = false;
                }
                if (!weirdResananceStyleUpgrade)
                { 
                    bool foundCardStillThere = false;

                    foreach (CardDisplay cardDisplay in cardDisplays)
                    {
                        if (cardDisplay.thisCardInfo != null)
                        {
                            if (card.uuid == cardDisplay.thisCardInfo.uuid)
                            {
                                foundCardStillThere = true;
                                break;
                            }
                        }
                    }
                    if (!foundCardStillThere)
                    {
                        CardDisplay foundCardToFocus = null;
                        //Debug.Log(cardInfo[0].location);
                        if (cardInfo[0].location == "spellboard")
                        {
                            foreach (CardDisplay cardDisplay in cardDisplays)
                            {
                                if (cardDisplay.thisCardInfo != null)
                                {
                                    GamePlayCard cardChecking = cardDisplay.thisCardInfo;
                                    GamePlayCard thisCard = card;
                                    if (thisCard.name == cardChecking.name)
                                    {
                                        foundCardToFocus = cardDisplay;
                                        break;
                                    }
                                }
                            }
                        }
                        if (foundCardToFocus != null)
                        {
                            foundCardToFocus.AddUpgrade(card);
                        }
                        else
                        {
                            GameObject newDisplay = Instantiate(cardDisplayPrefab, cardLayoutGroup);
                            CardDisplay cardDisplayScript = newDisplay.GetComponent<CardDisplay>();
                            cardDisplays.Add(cardDisplayScript);
                            cardDisplayScript.UpdateCardVisual(card, newUser, true, cardInfo);
                            if (GameplayManager.instance.oldData != null)
                            {
                                bool animated = false;
                                User oldUser = null;
                                GamePlayCard data = GameplayManager.instance.FindCardInOldData(cardDisplayScript.thisCardInfo.uuid, out oldUser);
                                if (data != null)
                                {
                                    if (data.location == "hand" || data.location == "archives" || data.location == "deck" || data.location == "discard")
                                    {
                                        animated = true;
                                        AnimationHandler.instance.AddMovedCardAnimation(cardDisplayScript, data, "", oldUser);
                                    }
                                }
                                if (!animated)
                                {
                                    if (GameplayManager.instance.cardJustPlayed != null)
                                    {
                                        if (GameplayManager.instance.cardJustPlayed.thisCardInfo.uuid == cardDisplayScript.thisCardInfo.uuid)
                                        {
                                            animated = true;
                                            AnimationHandler.instance.AddMovedCardAnimation(cardDisplayScript, GameplayManager.instance.cardJustPlayed.thisCardInfo, "", GameplayManager.instance.cardJustPlayed.user);
                                        }
                                    }
                                }

                                if (!animated)
                                {
                                    if (cardDisplayScript.thisCardInfo.location == "hand")
                                    {
                                        AnimationHandler.instance.AddMovedCardAnimation(cardDisplayScript, null, "remote_deck");
                                    }
                                    else if (cardDisplayScript.thisCardInfo.location == "deck")
                                    {
                                        AnimationHandler.instance.AddMovedCardAnimation(cardDisplayScript, null, "remote_hand");
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        foreach (CardDisplay cardDisplay in cardDisplays)
        {
            if (cardDisplay.upgrades.Count > 0)
            {
                cardDisplay.multipleCardBorder.SetActive(true);
                for (int i = 0; i < cardDisplay.upgrades.Count; i++)
                {
                    if (i != 0)
                    {
                        cardDisplay.upgrades[i].multipleCardBorder.SetActive(true);
                    }
                    else
                    {
                        cardDisplay.upgrades[i].multipleCardBorder.SetActive(false);
                    }
                }
            }
            else
            {
                cardDisplay.multipleCardBorder.SetActive(false);
            }
        }
    }

    public void UpdateSpacingFromContentWidth()
    {
        if (currentCardInfo != null)
        {
            if (currentCardInfo.Count > 0)
            {
                float totalContentWidth = 0;
                float containerWidth = layoutGroupRect.sizeDelta.x;
                float totalContentItems = 0;
                foreach (CardDisplay cardDisplay in cardDisplays)
                {
                    totalContentWidth += cardDisplay.thisRect.sizeDelta.x;
                    totalContentItems += 1;
                }
                float spacing = 10;
                if (currentCardInfo[0].location == "hand")
                {
                    if (totalContentItems - 1 > 0)
                    {
                        spacing = (containerWidth - totalContentWidth) / (totalContentItems - 1);
                    }
                    if (spacing < 10f)
                    {
                        horizontalZoneLayout.spacing = spacing;
                    }
                    else
                    {
                        horizontalZoneLayout.spacing = 10f;
                    }
                }
                else
                {
                    float extraWidth = 0;
                    if (totalContentItems - 1 > 0)
                    {
                        extraWidth =  (totalContentWidth + (10 * (totalContentItems - 1))) - containerWidth;
                        if (extraWidth > 0)
                        {
                            float reduceWidth = extraWidth / totalContentItems;
                            foreach (CardDisplay cardDisplay in cardDisplays)
                            {
                                cardDisplay.visualContainer.sizeDelta = new Vector2(
                                    cardDisplay.visualContainer.sizeDelta.x- reduceWidth,
                                    cardDisplay.visualContainer.sizeDelta.y);
                                cardDisplay.thisRect.sizeDelta = new Vector2(
                                    cardDisplay.thisRect.sizeDelta.x - reduceWidth,
                                    cardDisplay.thisRect.sizeDelta.y);
                            }
                        }
                    }
                }
            }
        }
    }

    public void UpdateSpacingAfterBattleVisuals()
    {
        if (currentCardInfo != null)
        {
            if (currentCardInfo.Count > 0)
            {
                float totalContentWidth = 0;
                float containerWidth = layoutGroupRect.sizeDelta.x;
                float totalContentItems = 0;
                float totalContentItemsCanChangeWidth = 0;
                foreach (CardDisplay cardDisplay in cardDisplays)
                {
                    totalContentWidth += cardDisplay.thisRect.sizeDelta.x;
                    totalContentItems += 1;
                    if (cardDisplay.thisCardInfo != null)
                    {
                        if (!cardDisplay.isInCombat)
                        {
                            totalContentItemsCanChangeWidth += 1;
                        }
                    }
                }
                float extraWidth = 0;
                if (totalContentItems - 1 > 0)
                {
                    extraWidth = (totalContentWidth + (10 * (totalContentItems - 1))) - containerWidth;
                    if (extraWidth > 0)
                    {
                        float reduceWidth = extraWidth / totalContentItemsCanChangeWidth;
                        foreach (CardDisplay cardDisplay in cardDisplays)
                        {
                            if (cardDisplay.thisCardInfo != null)
                            {
                                if (!cardDisplay.isInCombat)
                                {
                                    cardDisplay.visualContainer.sizeDelta = new Vector2(
                                    cardDisplay.visualContainer.sizeDelta.x - reduceWidth,
                                    cardDisplay.visualContainer.sizeDelta.y);
                                    cardDisplay.thisRect.sizeDelta = new Vector2(
                                        cardDisplay.thisRect.sizeDelta.x - reduceWidth,
                                        cardDisplay.thisRect.sizeDelta.y);
                                }
                            }
                        }
                    }
                }
            }
        }
    }

    public void AddFakeBlocker(float specialAttackerWidth)
    {
        GameObject newDisplay = Instantiate(cardDisplayPrefab, cardLayoutGroup);
        CardDisplay cardDisplayScript = newDisplay.GetComponent<CardDisplay>();
        cardDisplays.Add(cardDisplayScript);
        cardDisplayScript.UpdateCardVisual(null,null, true);
        cardDisplayScript.isInCombat = true;
        if (specialAttackerWidth != 0)
        {
            cardDisplayScript.thisRect.sizeDelta = new Vector2(specialAttackerWidth, cardDisplayScript.thisRect.sizeDelta.y);
        }
        newDisplay.transform.SetAsFirstSibling();
    }

    public void OnPointerEnter()
    {
        if (GameplayManager.instance.manualMode && GameplayManager.instance.cardDragged != null)
        {
            raycastImage.color = mmDragBackgroundColor;
        }
        GameplayManager.instance.currentManualModeDragZone = this;
        GameplayManager.instance.currentManualModeDragPile = "";

    }
    public void OnPointerExit()
    {
        raycastImage.color = defaultBackgroundColor;
        GameplayManager.instance.currentManualModeDragZone = null;
        GameplayManager.instance.currentManualModeDragPile = "";
    }
}
