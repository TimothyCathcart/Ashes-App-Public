using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardPlayedAnimation : MonoBehaviour
{
    public float normalizedTime;
    public float speed;
    public Image fadingImage;
    // Start is called before the first frame update
    public void OnEnable()
    {
        normalizedTime = 0;
        transform.localScale = Vector3.zero;
        fadingImage.color = new Color(fadingImage.color.r, fadingImage.color.g, fadingImage.color.b, 0);
    }

    // Update is called once per frame
    void Update()
    {
        normalizedTime += Time.deltaTime * speed;

        float animatedScale = Mathf.Lerp(0f, 2f, normalizedTime * 4f);
        float animatedAlpha = Mathf.Lerp(0f, 1f, normalizedTime * 4f);
        
        if (normalizedTime * 3f >= 2.5f)
        {
            float endTime = ((normalizedTime * 3f) - 2.5f)*2f;
            animatedScale = 2f;
            animatedAlpha = Mathf.Lerp(1f, 0f, endTime);
        }

        fadingImage.color = new Color(fadingImage.color.r, fadingImage.color.g, fadingImage.color.b, animatedAlpha);
        transform.localScale = new Vector3(animatedScale, animatedScale, 1f);

        if (normalizedTime >= 1)
        {
            gameObject.SetActive(false);
        }
    }
}
