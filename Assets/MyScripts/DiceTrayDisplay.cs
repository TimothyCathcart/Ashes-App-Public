using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
public class DiceTrayDisplay : MonoBehaviour, IPointerClickHandler
{
    public Image rayCastClicker;
    public bool selectedZoom;

    public float zoomTimer;
    public float zoomSpeed;
    public Transform zoomPos;
    public Transform unZoomedPos;
    public RectTransform diceDisplayTransform;

    public Canvas localCanvas;

    // Update is called once per frame
    void Update()
    {
        if (selectedZoom)
        {
            if (zoomTimer < 1)
            {
                zoomTimer += Time.deltaTime * zoomSpeed;
                if (zoomTimer > 1)
                {
                    zoomTimer = 1;
                }
            }
        }
        else
        {
            if (zoomTimer > 0)
            {
                zoomTimer -= Time.deltaTime * zoomSpeed;
                if (zoomTimer < 0)
                {
                    zoomTimer = 0;
                }
            }
        }
        diceDisplayTransform.localScale = Vector3.Lerp(Vector3.one,Vector3.one*2,zoomTimer);
        diceDisplayTransform.position = Vector3.Lerp(unZoomedPos.position, zoomPos.position, zoomTimer);
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        GameplayManager.instance.UnZoomDice();
        selectedZoom = true;
        rayCastClicker.raycastTarget = false;
        rayCastClicker.enabled = false;
        localCanvas.sortingOrder = 11;
    }

    public void UnZoom()
    {
        selectedZoom = false;
        rayCastClicker.raycastTarget = true;
        rayCastClicker.enabled = true;
        localCanvas.sortingOrder = 10;
    }
}
