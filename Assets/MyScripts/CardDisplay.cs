using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
public class CardDisplay : MonoBehaviour
{
    public Transform cardCentre;
    public Sprite conjurationFacedownSprite;

    public RectTransform thisRect;
    public float defaultWidth;
    public float extraWidthFromAttachments;

    public Animator animator;
    public Transform cardLayoutGroup;
    public GameObject cardDisplayPrefab;

    public Image UIImage;
    public Image faceDownImage;
    public Image artImage;
    public TMP_Text carNameText;

    public GamePlayCard thisCardInfo;
    public User user;
    public GameObject selectedGlow;

    public int damage;
    public TMP_Text damageText;
    public GameObject damageDisplay;
    public GameObject exhaustionDisplay;
    public int status;
    public TMP_Text statusText;
    public GameObject statusDisplay;
    public TMP_Text exhaustionMultiText;
    public GameObject exhaustionMultiDisplay;

    public GameObject attackDown;
    public GameObject attackUp;
    public GameObject defendDown;
    public GameObject defendUp;

    public List<GameObject> realCardStuff = new List<GameObject>();

    public List<CardDisplay> upgrades = new List<CardDisplay>();

    public GameObject attackDisplay;
    public Outline regularAttackOutline;
    public Outline flagAttackOutline;
    public TMP_Text attackText;

    public GameObject lifeDisplay;
    public Outline regularLifeOutline;
    public Outline flagLifeOutline;
    public TMP_Text lifeText;

    public GameObject recoverkDisplay;
    public Outline regularRecoverOutline;
    public Outline flagRecoverOutline;
    public TMP_Text recoverText;
    public GameObject unselectable;

    public GameObject diceDisplayPrefab;
    public List<DiceDisplay> diceDisplays = new List<DiceDisplay>();
    public Transform diceDisplaysLayoutParent;

    public GameObject costDisplayPrefab;
    public List<CostDisplay> costDisplays = new List<CostDisplay>();
    public Transform costDisplaysLayoutParent;

    public TMP_Text PBLifeText;
    public GameObject PBLifeDisplay;

    public TMP_Text PBBattlefieldText;
    public GameObject PBBattlefieldDisplay;

    public TMP_Text PBSpellBoardText;
    public GameObject PBSpellBoardDisplay;

    public RectTransform visualContainer;

    public bool isInCombat;

    public GameObject multipleCardBorder;

    public GameObject takeDamageFilter;

    public bool animating;

    public GameObject destroyParticalEffect;
    public GameObject healParticalEffect;
    public GameObject statusParticalEffect;
    public bool markedForDestuction;
    public bool markedForAppearenceInZone;

    public bool guarded;
    public GameObject PBGuardImage;
    public GameObject PBGuardUseAnimation;
    public GameObject PBGuardRecoverParticalEffect;

    public bool beingTargetDragged;
    public bool beingDragged;
    public RectTransform dragRect;
    public Vector2 normalLocalDragRect;
    public float resetDragSpeed;
    public float focusSpeed;
    public RectTransform nomralDragRect;

    public bool focused;

    public List<CardAbilityDisplay> abilityDisplays = new List<CardAbilityDisplay>();
    public GameObject cardAbilityPrefab;
    public Transform cardAbilityLayout;

    List<GamePlayCard> currentOtherCardsInZone = new List<GamePlayCard>();
    public void Awake()
    {
        normalLocalDragRect = nomralDragRect.localPosition;
    }

    public void UpdateCardVisual(GamePlayCard cardInfo, User newUser, bool newCard, List<GamePlayCard> otherCardsInZone = null)
    {
        currentOtherCardsInZone = otherCardsInZone;
        if (!markedForAppearenceInZone && thisRect != null)
        {
            isInCombat = false;
            thisRect.sizeDelta = new Vector2(defaultWidth, thisRect.sizeDelta.y);
            visualContainer.sizeDelta = new Vector2(defaultWidth, visualContainer.sizeDelta.y);
            float totalWidth = defaultWidth;
            attackDown.SetActive(false);
            attackUp.SetActive(false);
            defendDown.SetActive(false);
            defendUp.SetActive(false);

            if (newCard)
            {
                damageDisplay.SetActive(false);
                statusDisplay.SetActive(false);
            }

            exhaustionDisplay.SetActive(false);
            exhaustionMultiDisplay.SetActive(false);
            unselectable.SetActive(false);
            attackDisplay.SetActive(false);
            lifeDisplay.SetActive(false);
            recoverkDisplay.SetActive(false);

            PBLifeDisplay.SetActive(false);
            PBBattlefieldDisplay.SetActive(false);
            PBSpellBoardDisplay.SetActive(false);

            if (cardInfo != null)
            {
                if (cardInfo.facedown)
                {
                    if (cardInfo.type == "Conjuration")
                    {
                        faceDownImage.sprite = conjurationFacedownSprite;
                    }
                    faceDownImage.gameObject.SetActive(true);
                }
                else
                {
                    carNameText.text = cardInfo.name;
                    if (artImage.sprite == null || cardInfo.imageStub != thisCardInfo.imageStub)
                    {
                        AshesLiveAPI.instance.SetSpriteFromStub(artImage, cardInfo.imageStub);
                    }
                }

                int currentCardAbilityIndex = 0;
                //cardInfo.acquiredEffects
                
                if (cardInfo.tokens != null)
                {
                    int duplicate;
                    cardInfo.tokens.TryGetValue("duplicate", out duplicate);
                    if (duplicate > 0)
                    {
                        AddCardAbility("duplicate", duplicate, currentCardAbilityIndex);
                        currentCardAbilityIndex += 1;
                    }
                    int gravityFlux;
                    cardInfo.tokens.TryGetValue("gravityFlux", out gravityFlux);
                    if (gravityFlux > 0)
                    {
                        AddCardAbility("gravityFlux", gravityFlux, currentCardAbilityIndex);
                        currentCardAbilityIndex += 1;
                    }
                }
                if (cardInfo.armor > 0)
                {
                    AddCardAbility("armor", cardInfo.armor, currentCardAbilityIndex);
                    currentCardAbilityIndex += 1;
                }


                while (currentCardAbilityIndex < abilityDisplays.Count)
                {
                    Destroy(abilityDisplays[abilityDisplays.Count - 1].gameObject);
                    abilityDisplays.RemoveAt(abilityDisplays.Count-1);
                }


                selectedGlow.SetActive(cardInfo.selected);
                if (cardInfo.tokens != null)
                {
                    int tokens;
                    if (cardInfo.tokens.TryGetValue("damage", out tokens))
                    {
                        //Debug.Log(cardInfo.name+" damage");
                        if (!newCard)
                        {
                            //Debug.Log(tokens);
                            if (tokens > damage)
                            {
                                //Debug.Log(cardInfo.name + " add take damage animation");
                                AnimationHandler.instance.AddTakeDamageAnimation(this, tokens);
                            }
                            else if (tokens < damage)
                            {
                                AnimationHandler.instance.AddHealDamageAnimation(this, tokens);
                            }
                        }
                        else
                        {
                            //Debug.Log(tokens);
                            damageDisplay.SetActive(true);
                            damageText.text = tokens.ToString();
                        }
                        damage = tokens;
                    }
                    else
                    {
                        if (damage > 0)
                        {
                            AnimationHandler.instance.AddHealDamageAnimation(this, tokens);
                            damage = 0;
                        }
                        else
                        {
                            damageDisplay.SetActive(false);
                        }
                    }
                    if (cardInfo.tokens.TryGetValue("exhaustion", out tokens))
                    {
                        if (tokens > 1)
                        {
                            exhaustionMultiDisplay.SetActive(true);
                            exhaustionMultiText.text = tokens.ToString();
                        }
                        else
                        {
                            exhaustionDisplay.SetActive(true);
                        }


                    }
                    if (cardInfo.tokens.TryGetValue("status", out tokens))
                    {
                        if (!newCard)
                        {
                            if (tokens != status)
                            {
                                AnimationHandler.instance.ChangeStatusAnimation(this, tokens);
                                status = tokens;
                            }
                        }
                        else
                        {
                            statusDisplay.SetActive(true);
                            statusText.text = tokens.ToString();
                        }
                    }
                    else
                    {
                        if (status > 0)
                        {
                            status = 0;
                            AnimationHandler.instance.ChangeStatusAnimation(this, 0);
                        }
                        else
                        {
                            statusDisplay.SetActive(false);
                        }
                    }
                }

                if (cardInfo.type == "Phoenixborn")
                {
                    if (!newCard)
                    {
                        if (cardInfo.guarded && !guarded)
                        {
                            AnimationHandler.instance.AddUseGuardAnimation(this);
                            guarded = true;
                        }
                        if (!cardInfo.guarded && guarded)
                        {
                            AnimationHandler.instance.AddPBRecoverGuardAnimation(this);
                            guarded = false;
                        }
                    }
                    else
                    {
                        guarded = cardInfo.guarded;
                        PBGuardImage.SetActive(guarded);
                    }
                }



                if (cardInfo.dieUpgrades != null)
                {
                    List<DiceDisplay> tempDisplays = new List<DiceDisplay>(diceDisplays);
                    foreach (DiceDisplay diceDisplay in tempDisplays)
                    {
                        bool diceAlreadyThere = false;
                        foreach (GamePlayDie die in cardInfo.dieUpgrades)
                        {
                            if (die.uuid == diceDisplay.thisDiceInfo.uuid)
                            {
                                diceAlreadyThere = true;
                                diceDisplay.UpdateDiceVisual(die, newUser, false);
                                break;
                            }
                        }
                        if (!diceAlreadyThere)
                        {
                            diceDisplays.Remove(diceDisplay);
                            Destroy(diceDisplay.gameObject);
                        }
                    }

                    foreach (GamePlayDie die in cardInfo.dieUpgrades)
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
                            GameObject newDisplay = Instantiate(diceDisplayPrefab, diceDisplaysLayoutParent);
                            DiceDisplay diceDisplayScript = newDisplay.GetComponent<DiceDisplay>();
                            diceDisplays.Add(diceDisplayScript);
                            diceDisplayScript.UpdateDiceVisual(die, newUser, true);
                        }
                    }
                }
                if (!cardInfo.facedown)
                {
                    if (cardInfo.location == "hand" || cardInfo.location == "deck")
                    {
                        GamePlayCardData newData = GameplayManager.instance.GetCardData(cardInfo);
                        if (newData != null)
                        {
                            if (costDisplays.Count == 0)
                            {
                                foreach (CostArg cost in newData.cost.costs)
                                {
                                    GameObject newDisplay = Instantiate(costDisplayPrefab, costDisplaysLayoutParent);
                                    CostDisplay costDisplayScript = newDisplay.GetComponent<CostDisplay>();
                                    costDisplays.Add(costDisplayScript);
                                    costDisplayScript.UpdateCostVisual(cost, newUser);
                                }
                            }
                        }
                    }
                }

                List<GamePlayCard> cardsAttached = new List<GamePlayCard>();
                if (cardInfo.upgrades != null)
                {
                    cardsAttached.AddRange(cardInfo.upgrades);
                }
                if (cardInfo.childCards != null)
                {
                    cardsAttached.AddRange(cardInfo.childCards);
                }
                //Add code to find stupid resonance with card slot matching this card???
                if (currentOtherCardsInZone != null && cardInfo != null)
                {
                    if (cardInfo.id != null)
                    {
                        foreach (GamePlayCard otherCard in currentOtherCardsInZone)
                        {
                            if (otherCard.cardSlot == cardInfo.id.ToLower() &&
                                otherCard.cardSlot != otherCard.id.ToLower())
                            {
                                cardsAttached.Add(otherCard);
                            }
                        }
                    }
                }


                List<CardDisplay> tempCardDisplays = new List<CardDisplay>(upgrades);
                foreach (CardDisplay cardDisplay in tempCardDisplays)
                {
                    if (cardDisplay.thisCardInfo != null)
                    {
                        bool foundCardStillThere = false;
                        foreach (GamePlayCard card in cardsAttached)
                        {

                            if (card.uuid == cardDisplay.thisCardInfo.uuid)
                            {
                                cardDisplay.UpdateCardVisual(card, newUser, false);
                                totalWidth += extraWidthFromAttachments;
                                foundCardStillThere = true;
                                break;
                            }
                        }
                        if (!foundCardStillThere)
                        {
                            upgrades.Remove(cardDisplay);
                            Destroy(cardDisplay.gameObject);
                        }
                    }
                    else
                    {
                        upgrades.Remove(cardDisplay);
                        Destroy(cardDisplay.gameObject);
                    }
                }

                foreach (GamePlayCard card in cardsAttached)
                {
                    bool foundCardStillThere = false;

                    foreach (CardDisplay cardDisplay in upgrades)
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
                        GameObject newDisplay = Instantiate(cardDisplayPrefab, cardLayoutGroup);
                        CardDisplay cardDisplayScript = newDisplay.GetComponent<CardDisplay>();
                        upgrades.Add(cardDisplayScript);
                        cardDisplayScript.UpdateCardVisual(card, newUser, true);
                        totalWidth += extraWidthFromAttachments;
                        User oldUser = null;
                        GamePlayCard data = GameplayManager.instance.FindCardInOldData(cardDisplayScript.thisCardInfo.uuid, out oldUser);
                        if (data != null)
                        {
                            if (data.location == "hand" || data.location == "archives" || data.location == "deck" || data.location == "discard")
                            {
                                AnimationHandler.instance.AddMovedCardAnimation(cardDisplayScript, data, "", oldUser);
                            }
                        }
                    }
                }


                if ((cardInfo.type == "Ally" || cardInfo.type == "Conjuration") && !cardInfo.facedown)
                {
                    GamePlayCardData newData = GameplayManager.instance.GetCardData(cardInfo);
                    int stat = 0;
                    if (cardInfo.flags.TryGetValue("attack", out stat))
                    {
                        attackDisplay.SetActive(true);
                        regularAttackOutline.enabled = false;
                        flagAttackOutline.enabled = true;
                        attackText.text = stat.ToString();
                    }
                    else
                    {
                        if (newData != null)
                        {
                            attackDisplay.SetActive(true);
                            attackText.text = newData.attack.intArg.ToString();
                        }
                    }
                    if (cardInfo.flags.TryGetValue("life", out stat))
                    {
                        lifeDisplay.SetActive(true);
                        regularLifeOutline.enabled = false;
                        flagLifeOutline.enabled = true;
                        lifeText.text = stat.ToString();
                    }
                    else
                    {
                        if (newData != null)
                        {
                            lifeDisplay.SetActive(true);
                            lifeText.text = newData.life.intArg.ToString();
                        }
                    }

                    if (cardInfo.flags.TryGetValue("recover", out stat))
                    {
                        recoverkDisplay.SetActive(true);
                        regularRecoverOutline.enabled = false;
                        flagRecoverOutline.enabled = true;
                        recoverText.text = stat.ToString();
                    }
                    else
                    {
                        if (newData != null)
                        {
                            recoverkDisplay.SetActive(true);
                            recoverText.text = newData.recover.intArg.ToString();
                        }
                    }

                }
                if (cardInfo.unselectable)
                {
                    unselectable.SetActive(true);
                }
            }
            else
            {
                HideVisuals();
            }
            if (cardInfo != null)
            {
                if (cardInfo.type == "Phoenixborn")
                {
                    GamePlayCardData newData = GameplayManager.instance.GetCardData(cardInfo);

                    PBLifeDisplay.SetActive(true);
                    PBBattlefieldDisplay.SetActive(true);
                    PBSpellBoardDisplay.SetActive(true);

                    PBLifeText.text = newData.life.intArg.ToString();
                    PBSpellBoardText.text = newData.spellboard.intArg.ToString();
                    PBBattlefieldText.text = newData.battlefield.intArg.ToString();

                }
            }
            thisRect.sizeDelta = new Vector2(totalWidth, thisRect.sizeDelta.y);
        }
        //This must happen last for comparisons in display update
        user = newUser;
        thisCardInfo = cardInfo;
    }

    public void HideVisuals()
    {
        selectedGlow.SetActive(false);
        foreach (GameObject realObj in realCardStuff)
        {
            realObj.SetActive(false);
        }
        UIImage.color = Color.clear;
    }

    public void ShowVisuals()
    {
        if (selectedGlow != null)
        {
            selectedGlow.SetActive(true);
            foreach (GameObject realObj in realCardStuff)
            {
                realObj.SetActive(true);
            }
            faceDownImage.gameObject.SetActive(false);
            takeDamageFilter.SetActive(false);
            if (damage == 0)
            {
                damageDisplay.SetActive(false);
            }
            if(status == 0)
            {
                statusDisplay.SetActive(false);
            }
            //exhaustionDisplay.SetActive(false);
            //exhaustionMultiDisplay.SetActive(false);
            UIImage.color = Color.white;
        }
    }

    public void AddUpgrade(GamePlayCard cardInfo)
    {
        GameObject newDisplay = Instantiate(cardDisplayPrefab, cardLayoutGroup);
        CardDisplay cardDisplayScript = newDisplay.GetComponent<CardDisplay>();
        upgrades.Add(cardDisplayScript);
        cardDisplayScript.UpdateCardVisual(cardInfo, user, true);
        thisRect.sizeDelta = new Vector2(thisRect.sizeDelta.x + extraWidthFromAttachments, thisRect.sizeDelta.y);
        User oldUser = null;
        
        GamePlayCard data = GameplayManager.instance.FindCardInOldData(cardDisplayScript.thisCardInfo.uuid, out oldUser);
        if (data != null)
        {
           Debug.Log(data.cardSlot+" now "+ cardInfo.cardSlot);
           if (data.location == "hand" || data.location == "archives" || data.location == "deck" || data.location == "discard"
                || 
                (data.cardSlot != cardInfo.cardSlot))
            {
                AnimationHandler.instance.AddMovedCardAnimation(cardDisplayScript, data, "", oldUser);
            }
        }
    }

    public void DisplayAttacking()
    {
        isInCombat = true;
        if (GameplayManager.instance.localUser.name == user.username)
        {
            attackUp.SetActive(true);
        }
        else
        {
            attackDown.SetActive(true);
        }
    }
    public void DisplayDefending(float specialAttackerWidth)
    {
        isInCombat = true;
        bool skipResize = false;
        if (thisCardInfo != null)
        {
            if (thisCardInfo.type == "Phoenixborn")
            {
                skipResize = true;
            }
        }
        if (!skipResize)
        {
            if (specialAttackerWidth > thisRect.sizeDelta.x)
            {
                thisRect.sizeDelta = new Vector2(specialAttackerWidth, thisRect.sizeDelta.y);
                visualContainer.sizeDelta = new Vector2(specialAttackerWidth, visualContainer.sizeDelta.y);
            }
        }
        if (thisCardInfo != null)
        {
            if (thisCardInfo.type == "Phoenixborn")
            {
                if (GameplayManager.instance.localUser.name == user.username)
                {
                    //defendUp.SetActive(true);
                }
                else
                {
                    //defendDown.SetActive(true);
                }
            }
        }
    }

    public void OnClick()
    {
        if (thisCardInfo != null && !animating)
        {
            if (!thisCardInfo.facedown)
            {
                
                if (user.username == AshtekiAPIManager.instance.userLoggedIn.username)
                {
                    if (thisCardInfo.location == "hand")
                    {
                        GameplayManager.instance.potentialCardPlaying = this;
                    }
                }

            }

            if (GameplayManager.instance.manualMode)
            {
                GameplayManager.instance.PopulateManualModeMenu(this,"main");
            }
            else
            {
                AshtekiSocket.instance.CardClicked(user.username, thisCardInfo.uuid);
            }
        }
    }
    public void OnHoverEnter()
    {
        if (thisCardInfo != null)
        {
            if (!thisCardInfo.facedown)
            {
                GameplayManager.instance.PreviewCard(thisCardInfo, artImage.sprite);
                if (thisCardInfo.location == "hand" && !animating)
                {
                    animator.SetBool("Highlight", true);
                }
            }
            else if (thisCardInfo.name != null)
            {
                GameplayManager.instance.PreviewCardStub(thisCardInfo.imageStub);
            }
        }
    }
    public void OnHoverLeave()
    {
        if (thisCardInfo != null)
        {
            if (!thisCardInfo.facedown)
            {
                GameplayManager.instance.HidePreviewCard();
                if (thisCardInfo.location != null && !animating)
                {
                    if (thisCardInfo.location == "hand")
                    {
                        if (!beingDragged)
                        {
                            animator.SetBool("Highlight", false);
                        }
                    }
                }
            }
            else if (thisCardInfo.name != null)
            {
                GameplayManager.instance.HidePreviewCard();
            }
        }
    }
    public Vector2 dragOffSet;
    public Vector3 dragScaleTarget;
    public float dragScaleTimer;
    public float dragScaleSpeed;

    public void OnDragBegin(PointerEventData eventData)
    {
        if (thisCardInfo != null && !animating)
        {
            if (!thisCardInfo.facedown)
            {
                
                if (user.username == AshtekiAPIManager.instance.userLoggedIn.username)
                {
                    if (thisCardInfo.location == "hand" || GameplayManager.instance.manualMode)
                    {
                        dragOffSet = (Vector2)dragRect.position - eventData.position;
                        beingDragged = true;
                        GameplayManager.instance.cardDragged = this;
                        if (GameplayManager.instance.manualMode)
                        {
                            foreach (ZoneDisplay zone in GameplayManager.instance.allZoneDisplays)
                            {
                                zone.raycastImage.enabled =true;
                                if (zone.MMPosition != null)
                                {
                                    zone.transform.position = zone.MMPosition.position;
                                }
                            }
                            foreach (MMPileDetection pileDetection in GameplayManager.instance.pileDetections)
                            {
                                pileDetection.raycastImage.enabled = true;
                            }
                        }
                    }
                }
                
            }
        }
    }
    public void OnDragEnd()
    {
        if (GameplayManager.instance.potentialCardPlaying != this)
        {
            animator.SetBool("Highlight", false);
        }

        beingDragged = false;
        if (dragRect.position.y > GameplayManager.instance.dragPlayYTarget.position.y)
        {
            GameplayManager.instance.TryToFastPlayCard(thisCardInfo);
        }
        GameplayManager.instance.cardDragged = null;

        foreach (ZoneDisplay zone in GameplayManager.instance.allZoneDisplays)
        {
            zone.raycastImage.enabled = false;
            if (zone.MMPosition != null)
            {
                zone.transform.position = zone.defaultPosition.position;
            }
        }
        foreach (MMPileDetection pileDetection in GameplayManager.instance.pileDetections)
        {
            pileDetection.raycastImage.enabled = false;
        }
        if (GameplayManager.instance.manualMode && GameplayManager.instance.currentManualModeDragZone != null)
        {
            AshtekiSocket.instance.ManualModeDragCard(this, GameplayManager.instance.currentManualModeDragZone);
        }
        else if (GameplayManager.instance.manualMode && GameplayManager.instance.currentManualModeDragPile != null)
        {
            AshtekiSocket.instance.ManualModeDragCard(this, GameplayManager.instance.currentManualModeDragPile);
        }
        else if (GameplayManager.instance.manualMode && GameplayManager.instance.currentManualModeDragZone != null)
        {
            AshtekiSocket.instance.ManualModeDragCard(this, GameplayManager.instance.currentManualModeDragPile);
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (beingDragged)
        {
            dragRect.position = eventData.position + dragOffSet;
        }
    }

    public void Update()
    {
        normalLocalDragRect = nomralDragRect.localPosition;
        bool scalingUp = false;
        if (focused)
        {
            float distanceFactor = Vector3.Distance(dragRect.position, GameplayManager.instance.focusedFacePos.position);
            distanceFactor /= 10;
            distanceFactor = Mathf.Max(distanceFactor,1f);
            animator.SetBool("Highlight", true);
            dragRect.position = Vector2.MoveTowards(dragRect.position, GameplayManager.instance.focusedFacePos.position, Time.deltaTime * focusSpeed * distanceFactor);
            dragRect.localScale = Vector3.MoveTowards(dragRect.localScale, new Vector3(1.5f,1.5f,1.5f), Time.deltaTime * focusSpeed * distanceFactor);
        }
        else
        {
            if (!beingDragged)
            {
                if (dragRect.localPosition != (Vector3)normalLocalDragRect)
                {
                    dragRect.localPosition = Vector2.MoveTowards(dragRect.localPosition, normalLocalDragRect, Time.deltaTime * resetDragSpeed);
                }
            }
            else
            {
                if (dragRect.position.y > GameplayManager.instance.dragPlayYTarget.position.y && !GameplayManager.instance.manualMode)
                {
                    scalingUp = true;
                    dragScaleTimer += Time.deltaTime * dragScaleSpeed;
                    if (dragScaleTimer > 1)
                    {
                        dragScaleTimer = 1;
                    }
                }
                else if (GameplayManager.instance.manualMode)
                {
                    scalingUp = true;
                    dragScaleTimer += Time.deltaTime * dragScaleSpeed;
                    if (dragScaleTimer > 0.3f)
                    {
                        dragScaleTimer = 0.3f;
                    }
                }
            }
            if (!scalingUp)
            {
                dragScaleTimer -= Time.deltaTime * dragScaleSpeed;
                if (dragScaleTimer < 0)
                {
                    dragScaleTimer = 0;
                }
            }
            dragRect.localScale = Vector3.Lerp(Vector3.one, dragScaleTarget, dragScaleTimer);
        }
    }

    public void AddCardAbility(string abilityName, int abilityValue, int abilityIndex)
    {
        if (abilityIndex >= abilityDisplays.Count)
        {
            GameObject newAbility = Instantiate(cardAbilityPrefab, cardAbilityLayout);
            CardAbilityDisplay display = newAbility.GetComponent<CardAbilityDisplay>();
            abilityDisplays.Add(display);
            display.UpdateDisplay(abilityName, abilityValue);
        }
        else
        {
            abilityDisplays[abilityIndex].UpdateDisplay(abilityName, abilityValue);
        }
    }
}
