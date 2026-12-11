using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class MMZoneDetection : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public ZoneDisplay zone;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnPointerEnter(PointerEventData data)
    {
        zone.OnPointerEnter();
    }
    public void OnPointerExit(PointerEventData data)
    {
        zone.OnPointerExit();
    }
}
