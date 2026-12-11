using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;

public class CustomCanvasScaler : MonoBehaviour
{
    public CanvasScaler scaler;
    public float oldRatio;

    // Update is called once per frame
    void Update()
    {
        float ratio = (float)Screen.height / (float)Screen.width;
        if (ratio != oldRatio)
        {
            oldRatio = ratio;
            if (ratio > 0.5f)
            {
                scaler.matchWidthOrHeight = 0;
            }
            else
            {
                scaler.matchWidthOrHeight = 1;
            }
        }
    }
}
