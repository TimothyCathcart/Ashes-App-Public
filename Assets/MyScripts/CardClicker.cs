using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
public class CardClicker : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler, IBeginDragHandler, IEndDragHandler, IDragHandler
{
    public CardDisplay display;
    public Image clickerRayCast;

    public void OnPointerDown(PointerEventData eventData)
    {
        transform.localScale = new Vector3(10, 10, 1);
    }
    public void OnPointerUp(PointerEventData eventData)
    {
        if (!GameplayManager.instance.spectating)
        {
            transform.localScale = Vector3.one;
            display.OnClick();
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        display.OnHoverEnter();
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        display.OnHoverLeave();
    }
    public void OnBeginDrag(PointerEventData eventData)
    {
        clickerRayCast.raycastTarget = false;
        // this gets logged after about 500 milliseconds
        display.OnDragBegin(eventData);
    }
    public void OnEndDrag(PointerEventData eventData)
    {
        clickerRayCast.raycastTarget = true;
        // this gets logged after about 500 milliseconds
        display.OnDragEnd();
    }
    public void OnDrag(PointerEventData eventData)
    {
        // this gets logged after about 500 milliseconds
        display.OnDrag(eventData);
    }
}
