using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class CardAbilityClicker : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public CardAbilityDisplay display;
    // Start is called before the first frame update
    public void OnPointerEnter(PointerEventData eventData)
    {
        display.OnPointerEnter();
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        display.OnPointerExit();
    }
}
