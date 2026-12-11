using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DiceUseAnimation : MonoBehaviour
{
    public float normalizedTime;
    public float speed;
    public Image fadingImage;
    // Start is called before the first frame update
    public void OnEnable()
    {
        normalizedTime = 0;
        transform.localScale = Vector3.one;
        fadingImage.color = new Color(fadingImage.color.r, fadingImage.color.g, fadingImage.color.b, 1);
    }

    // Update is called once per frame
    void Update()
    {
        normalizedTime += Time.deltaTime * speed;
        float animatedScale = Mathf.Lerp(1f, 3f, normalizedTime);
        transform.localScale = new Vector3(animatedScale, animatedScale, 1);
        float animatedAlpha = Mathf.Lerp(1f, 0f, normalizedTime);
        fadingImage.color = new Color(fadingImage.color.r, fadingImage.color.g, fadingImage.color.b, animatedAlpha);

        if (normalizedTime >= 1)
        {
            gameObject.SetActive(false);
        }
    }
}
