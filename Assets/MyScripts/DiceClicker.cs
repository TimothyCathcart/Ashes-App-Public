using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;


public class DiceClicker : MonoBehaviour, IPointerClickHandler
{
    public DiceDisplay display;


    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log("Dice Click");
        display.OnClick();
    }
}
