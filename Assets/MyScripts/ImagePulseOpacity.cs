using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ImagePulseOpacity : MonoBehaviour
{
    public Image glow;
    public float glowMinA;
    public float glowMaxA;
    public bool positiveTrajectory;
    public float speed;
    public float normalizedTime;


    // Update is called once per frame
    void Update()
    {
        if (positiveTrajectory)
        {
            normalizedTime += Time.deltaTime * speed;
            if (normalizedTime > 1)
            {
                positiveTrajectory = false;
            }
        }
        else
        {
            normalizedTime -= Time.deltaTime * speed;
            if (normalizedTime < 0)
            {
                positiveTrajectory = true;
            }
        }
        glow.color = new Color(glow.color.r, glow.color.g, glow.color.b, Mathf.Lerp(glowMinA,glowMaxA,normalizedTime));
    }
}
