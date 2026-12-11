using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationHandler : MonoBehaviour
{
    public static AnimationHandler instance;
    public List<GameplayAnimationEvent> eventsOnAnimationStack = new List<GameplayAnimationEvent>();

    public bool animating;

    public GameObject cardMovePrefab;
    public GameObject gameUICanvas;
    public Coroutine currentAnimationCoroutine;

    public void Awake()
    {
        instance = this;
    }
    public void CancelAllAnimations()
    {
        if (currentAnimationCoroutine != null)
        {
            StopCoroutine(currentAnimationCoroutine);
        }
        foreach (GameplayAnimationEvent eventElement in eventsOnAnimationStack)
        {
            Destroy(eventElement);
      
        }
        eventsOnAnimationStack.Clear();
    }

    public void CardPlayedAnimation(string cardPlayedSpriteStub)
    {
        CardPlayedAnimationEvent newEvent = gameObject.AddComponent<CardPlayedAnimationEvent>();
        newEvent.cardPlayedSpriteStub = cardPlayedSpriteStub;
        eventsOnAnimationStack.Add(newEvent);
        if (!animating)
        {
            TryStartNextAnimation();
        }
    }

    public void AddUseGuardAnimation(CardDisplay PBGuarding)
    {
        PBGuarding.animating = true;
        PBGuardUseAnimationEvent newEvent = gameObject.AddComponent<PBGuardUseAnimationEvent>();
        newEvent.PBGuarding = PBGuarding;
        eventsOnAnimationStack.Add(newEvent);
        if (!animating)
        {
            TryStartNextAnimation();
        }
    }

    public void AddTakeDamageAnimation(CardDisplay cardTakingDamage, int newDamage)
    {
        cardTakingDamage.animating = true;
        TakeDamageAnimationEvent newEvent = gameObject.AddComponent<TakeDamageAnimationEvent>();
        newEvent.cardToTakeDamage = cardTakingDamage;
        newEvent.newDamageAmount = newDamage;
        eventsOnAnimationStack.Add(newEvent);
        if (!animating)
        {
            TryStartNextAnimation();
        }
    }

    public void AddHealDamageAnimation(CardDisplay cardHealing, int newDamage)
    {
        cardHealing.animating = true;
        HealAnimationEvent newEvent = gameObject.AddComponent<HealAnimationEvent>();
        newEvent.cardToHeal = cardHealing;
        newEvent.newDamageAmount = newDamage;
        eventsOnAnimationStack.Add(newEvent);
        if (!animating)
        {
            TryStartNextAnimation();
        }
    }

    public void AddPBRecoverGuardAnimation(CardDisplay pbRecovering)
    {
        pbRecovering.animating = true;
        RecoverGuardAnimationEvent newEvent = gameObject.AddComponent<RecoverGuardAnimationEvent>();
        newEvent.pbRecovering = pbRecovering;
        eventsOnAnimationStack.Add(newEvent);
        if (!animating)
        {
            TryStartNextAnimation();
        }
    }


    public void ChangeStatusAnimation(CardDisplay cardChanging, int newStatus)
    {
        cardChanging.animating = true;
        ChangeStatusTokenAnimationEvent newEvent = gameObject.AddComponent<ChangeStatusTokenAnimationEvent>();
        newEvent.cardToChangeStatusTokens = cardChanging;
        newEvent.newStatusTokenAmount = newStatus;
        eventsOnAnimationStack.Add(newEvent);
        if (!animating)
        {
            TryStartNextAnimation();
        }
    }

    public void AddDestroyedCardAnimation(ZoneDisplay zone, CardDisplay cardDestroyed)
    {
        Debug.Log("Added Destruction Animation");
        cardDestroyed.animating = true;
        cardDestroyed.markedForDestuction = true;
        CardDestoryedAnimationEvent newEvent = gameObject.AddComponent<CardDestoryedAnimationEvent>();
        newEvent.zone = zone;
        newEvent.cardDestoryed = cardDestroyed;
        eventsOnAnimationStack.Add(newEvent);
        if (!animating)
        {
            TryStartNextAnimation();
        }
    }

    public void AddMovedCardAnimation(CardDisplay cardMoved, GamePlayCard previousStateData, string previousStatePresumedLocation = "", User oldUser = null)
    {
        cardMoved.animating = true;
        cardMoved.markedForAppearenceInZone = true;
        cardMoved.HideVisuals();
        CardMovedAnimationEvent newEvent = gameObject.AddComponent<CardMovedAnimationEvent>();
        newEvent.cardMoved = cardMoved;
        newEvent.zoneMovedTo = GameplayManager.instance.FindZoneDisplayFromData(cardMoved.thisCardInfo, cardMoved.user);
        if (previousStateData != null)
        {
            newEvent.zoneMovedFrom = GameplayManager.instance.FindZoneDisplayFromData(previousStateData, oldUser);//Needs to be old user for cards transfering control.
        }
        else
        {
            newEvent.zoneMovedFrom = GameplayManager.instance.FindZoneDisplayFromString(previousStatePresumedLocation);
        }
        if (newEvent.zoneMovedFrom == null)
        {
            Debug.Log(previousStateData.location);
        }
        if (GameplayManager.instance.cardJustPlayedThisDataSet.Contains(cardMoved.thisCardInfo.name) && GameplayManager.instance.cardJustPlayed != null)
        {
            Debug.Log("Added special play animation from focused card");
            GameplayManager.instance.cardJustPlayedThisDataSet.Clear();
            newEvent.focusedCard = GameplayManager.instance.cardJustPlayed;
            GameplayManager.instance.cardJustPlayed = null;
            newEvent.movedFromFocusCardPos = true;
        }

        eventsOnAnimationStack.Add(newEvent);
        if (!animating)
        {
            TryStartNextAnimation();
        }
    }

    

    public void AddDiceUsedAnimation(DiceDisplay diceUsed)
    {
        diceUsed.animating = true;
        DiceUseAnimationEvent newEvent = gameObject.AddComponent<DiceUseAnimationEvent>();
        newEvent.diceUsed = diceUsed;
        eventsOnAnimationStack.Add(newEvent);
        if (!animating)
        {
            TryStartNextAnimation();
        }
    }

    public void TryStartNextAnimation()
    {
        if (eventsOnAnimationStack.Count > 0)
        {
            animating = true;
            eventsOnAnimationStack[0].StartAnimation();
        }
        else
        {
            animating = false;
        }
    }

    public void AnimationEnded()
    {
        Destroy(eventsOnAnimationStack[0]);
        eventsOnAnimationStack.RemoveAt(0);
        TryStartNextAnimation();
    }
}

public class GameplayAnimationEvent : MonoBehaviour
{
    public virtual void StartAnimation()
    {

    }
}

public class TakeDamageAnimationEvent : GameplayAnimationEvent
{
    public CardDisplay cardToTakeDamage;

    public int newDamageAmount;

    public override void StartAnimation()
    {
        AnimationHandler.instance.currentAnimationCoroutine = StartCoroutine(DamageAnimation());
    }

    IEnumerator DamageAnimation()
    {
        cardToTakeDamage.damageText.text = newDamageAmount.ToString();
        cardToTakeDamage.damageDisplay.SetActive(true);
        if (GlobalManager.instance.animations)
        {
            cardToTakeDamage.takeDamageFilter.SetActive(true);
            ScreenShake.instance.Shake();
            yield return new WaitForSeconds(0.2f);
            cardToTakeDamage.takeDamageFilter.SetActive(false);
        }
        cardToTakeDamage.animating = false;
        AnimationHandler.instance.AnimationEnded();
    }
}

public class HealAnimationEvent : GameplayAnimationEvent
{
    public CardDisplay cardToHeal;

    public int newDamageAmount;

    public override void StartAnimation()
    {
        AnimationHandler.instance.currentAnimationCoroutine = StartCoroutine(HealAnimation());
    }

    IEnumerator HealAnimation()
    {
        cardToHeal.damageText.text = newDamageAmount.ToString();
        if (newDamageAmount <= 0)
        {
            cardToHeal.damageDisplay.SetActive(false);
        }
        if (GlobalManager.instance.animations)
        {
            cardToHeal.healParticalEffect.SetActive(true);
            yield return new WaitForSeconds(0.7f);
            cardToHeal.healParticalEffect.SetActive(false);
        }
        cardToHeal.animating = false;
        AnimationHandler.instance.AnimationEnded();
    }
}

public class RecoverGuardAnimationEvent : GameplayAnimationEvent
{
    public CardDisplay pbRecovering;

    public override void StartAnimation()
    {
        AnimationHandler.instance.currentAnimationCoroutine = StartCoroutine(HealAnimation());
    }

    IEnumerator HealAnimation()
    {
        pbRecovering.PBGuardImage.SetActive(false);
        if (GlobalManager.instance.animations)
        {
            pbRecovering.PBGuardRecoverParticalEffect.SetActive(true);
            yield return new WaitForSeconds(0.7f);
            pbRecovering.PBGuardRecoverParticalEffect.SetActive(false);
        }
        pbRecovering.animating = false;
        AnimationHandler.instance.AnimationEnded();
    }
}


public class ChangeStatusTokenAnimationEvent : GameplayAnimationEvent
{
    public CardDisplay cardToChangeStatusTokens;

    public int newStatusTokenAmount;

    public override void StartAnimation()
    {
        AnimationHandler.instance.currentAnimationCoroutine = StartCoroutine(StatusUpdateAnimation());
    }

    IEnumerator StatusUpdateAnimation()
    {
        if (cardToChangeStatusTokens != null)
        {
            cardToChangeStatusTokens.statusText.text = newStatusTokenAmount.ToString();
            if (newStatusTokenAmount <= 0)
            {
                cardToChangeStatusTokens.statusDisplay.SetActive(false);
            }
            else
            {
                cardToChangeStatusTokens.statusDisplay.SetActive(true);
            }
            if (GlobalManager.instance.animations)
            {
                cardToChangeStatusTokens.statusParticalEffect.SetActive(true);
                yield return new WaitForSeconds(0.7f);
                if (cardToChangeStatusTokens != null)
                {
                    cardToChangeStatusTokens.statusParticalEffect.SetActive(false);
                }
            }
        }
        cardToChangeStatusTokens.animating = false;
        AnimationHandler.instance.AnimationEnded();
    }
}

public class CardDestoryedAnimationEvent : GameplayAnimationEvent
{
    public CardDisplay cardDestoryed;
    public ZoneDisplay zone;
    public override void StartAnimation()
    {
        AnimationHandler.instance.currentAnimationCoroutine = StartCoroutine(DestroyAnimation());
    }

    IEnumerator DestroyAnimation()
    {
        if (GlobalManager.instance.animations)
        {
            cardDestoryed.takeDamageFilter.SetActive(true);
            ScreenShake.instance.Shake();
            yield return new WaitForSeconds(0.1f);
            cardDestoryed.destroyParticalEffect.SetActive(true);
            cardDestoryed.takeDamageFilter.SetActive(false);
            yield return new WaitForSeconds(0.1f);
            cardDestoryed.HideVisuals();
            yield return new WaitForSeconds(0.6f);
        }
        zone.cardDisplays.Remove(cardDestoryed);
        cardDestoryed.animating = false;
        Destroy(cardDestoryed.gameObject);
        AnimationHandler.instance.AnimationEnded();
    }
}

public class CardMovedAnimationEvent : GameplayAnimationEvent
{
    public CardDisplay cardMoved;
    public ZoneDisplay zoneMovedTo;
    public ZoneDisplay zoneMovedFrom;
    GameObject movingAnimationCard;
    public bool movedFromFocusCardPos;
    public CardDisplay focusedCard;
    public override void StartAnimation()
    {
        AnimationHandler.instance.currentAnimationCoroutine = StartCoroutine(MoveAnimation());
    }

    IEnumerator MoveAnimation()
    {
        if (GlobalManager.instance.animations)
        {
            if (zoneMovedFrom != null)
            {
                movingAnimationCard = Instantiate(AnimationHandler.instance.cardMovePrefab, AnimationHandler.instance.gameUICanvas.transform);
                CardMovementAnimation movementScript = movingAnimationCard.GetComponent<CardMovementAnimation>();
                movementScript.cardFront = cardMoved.artImage.sprite;
                movementScript.cardBack = cardMoved.faceDownImage.sprite;
                movementScript.cardArt.sprite = movementScript.cardBack;

                bool usedZoneTo = false;
                if (zoneMovedTo != null)
                {
                    if (zoneMovedTo.nameID == "deck" || zoneMovedTo.nameID == "discard" || zoneMovedTo.nameID == "archives")
                    {
                        movementScript.destination = zoneMovedTo.cardAnimationSpawnPoint.transform.position;
                        movementScript.endTransform = zoneMovedTo.cardAnimationSpawnPoint.transform;
                        usedZoneTo = true;
                    }
                }
                if (!usedZoneTo)
                {
                    if (cardMoved != null)
                    {
                        movementScript.destination = cardMoved.cardCentre.transform.position;
                        movementScript.endTransform = cardMoved.cardCentre;
                    }
                }

                if (movedFromFocusCardPos)
                {
                    Debug.Log("Played focus card animation");
                    movementScript.startPos = focusedCard.dragRect.position;
                    Destroy(focusedCard.gameObject);
                }
                else
                {
                    movementScript.startPos = zoneMovedFrom.cardAnimationSpawnPoint.transform.position;
                }
                movingAnimationCard.transform.position = movementScript.startPos;
            }
            else
            {
                Debug.LogError("Could not find zone");
            }
            while (movingAnimationCard != null)
            {
                yield return null;
            }
        }
        if (movedFromFocusCardPos && !GlobalManager.instance.animations)
        {
            Destroy(focusedCard.gameObject);
        }
        cardMoved.animating = false;
        cardMoved.markedForAppearenceInZone = false;
        cardMoved.ShowVisuals();
        cardMoved.UpdateCardVisual(cardMoved.thisCardInfo, cardMoved.user, false);
        AnimationHandler.instance.AnimationEnded();
    }
}

public class DiceUseAnimationEvent : GameplayAnimationEvent
{
    public DiceDisplay diceUsed;

    public override void StartAnimation()
    {
        AnimationHandler.instance.currentAnimationCoroutine = StartCoroutine(DiceAnimation());
    }

    IEnumerator DiceAnimation()
    {
        if (GlobalManager.instance.animations)
        {
            diceUsed.diceUseAnimation.SetActive(true);
            yield return new WaitForSeconds(0.2f);
            //diceUsed.diceUseAnimation.SetActive(false);
        }
        diceUsed.animating = false;
        AnimationHandler.instance.AnimationEnded();
    }
}

public class PBGuardUseAnimationEvent : GameplayAnimationEvent
{
    public CardDisplay PBGuarding;

    public override void StartAnimation()
    {
        AnimationHandler.instance.currentAnimationCoroutine = StartCoroutine(GuardAnimation());
    }

    IEnumerator GuardAnimation()
    {
        PBGuarding.PBGuardImage.SetActive(true);
        if (GlobalManager.instance.animations)
        {
            PBGuarding.PBGuardUseAnimation.SetActive(true);
            yield return new WaitForSeconds(0.2f);
        }
        PBGuarding.animating = false;
        AnimationHandler.instance.AnimationEnded();
    }
}

public class CardPlayedAnimationEvent : GameplayAnimationEvent
{
    //public Sprite cardPlayedSprite;
    public string cardPlayedSpriteStub;

    public override void StartAnimation()
    {
        AnimationHandler.instance.currentAnimationCoroutine = StartCoroutine(CardPlayedAnimation());
    }

    IEnumerator CardPlayedAnimation()
    {
        if (GlobalManager.instance.animations)
        {
            GameplayManager.instance.cardPlayedAnimation.SetActive(true);
            AshesLiveAPI.instance.SetSpriteFromStub(GameplayManager.instance.cardPlayedAnimationImage, cardPlayedSpriteStub);
            yield return new WaitForSeconds(0.3f);
        }
        AnimationHandler.instance.AnimationEnded();
    }

   
}


