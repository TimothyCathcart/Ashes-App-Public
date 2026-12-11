using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ShowZoneTrigger : MonoBehaviour, IPointerClickHandler
{
    public GameObject display;
    public void OnPointerClick(PointerEventData eventData)
    {
        bool newActive = !display.activeSelf;
        GameplayManager.instance.HidePileContents();
        display.SetActive(newActive);
    }
}
