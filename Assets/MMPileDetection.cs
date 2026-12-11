using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MMPileDetection : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Image raycastImage;
    public Color defaultBackgroundColor;
    public Color mmDragBackgroundColor;
    public string pileName;

    public void Awake()
    {
        defaultBackgroundColor = raycastImage.color;
    }

    public void OnPointerEnter(PointerEventData data)
    {
        if (GameplayManager.instance.manualMode && GameplayManager.instance.cardDragged != null)
        {
            raycastImage.color = mmDragBackgroundColor;
        }
        GameplayManager.instance.currentManualModeDragPile = pileName;
        GameplayManager.instance.currentManualModeDragZone = null;
    }
    public void OnPointerExit(PointerEventData data)
    {
        raycastImage.color = defaultBackgroundColor;
        GameplayManager.instance.currentManualModeDragPile = "";
        GameplayManager.instance.currentManualModeDragZone = null;
    }
}
