using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardMovementAnimation : MonoBehaviour
{
    public float speed;
    public float minSpeed;
    public float deExcelerate;
    public Vector2 startPos;
    public Transform endTransform;
    public Vector2 destination;
    public float normalizedPos;

    public Image cardArt;
    public Sprite cardBack;
    public Sprite cardFront;

    void Start()
    {
        
    }

    void Update()
    {
        if (endTransform != null)
        {
            destination = endTransform.position;
        }
        transform.position = Vector2.Lerp(startPos, destination, normalizedPos);
        if (normalizedPos >= 1)
        {
            //normalizedPos = 0;
            Destroy(gameObject);
        }
        speed -= deExcelerate*Time.deltaTime;
        if (speed <= minSpeed)
        {
            speed = minSpeed;
        }
        normalizedPos += Time.deltaTime * speed;

        float xScale = Mathf.Abs(1 - (normalizedPos*2));
        


        transform.localScale = new Vector3(xScale, 1, 1);

        if (normalizedPos >= 0.5f)
        {
            cardArt.sprite = cardFront;
        }
        else
        {
            cardArt.sprite = cardBack;
        }
    }
}
