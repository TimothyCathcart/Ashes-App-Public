using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;

public class ParticleUIAnimation : MonoBehaviour
{
    public float fps;
    public float frameTimer;
    public List<Sprite> animationFrames = new List<Sprite>();
    public int currentAnimationFrameIndex;
    public Image animationImage;
    // Update is called once per frame

    public void Start()
    {
        animationImage.sprite = animationFrames[currentAnimationFrameIndex];
    }
    public void OnEnable()
    {
        currentAnimationFrameIndex = 0;
        animationImage.sprite = animationFrames[currentAnimationFrameIndex];
        frameTimer = 0;
        animationImage.enabled = true;
    }
    void Update()
    {
        if (animationImage.enabled)
        {
            frameTimer += Time.deltaTime;
            if (frameTimer >= 1f / fps)
            {
                frameTimer -= 1f / fps;
                currentAnimationFrameIndex += 1;
                if (currentAnimationFrameIndex < animationFrames.Count)
                {
                    animationImage.sprite = animationFrames[currentAnimationFrameIndex];
                }
                else
                {
                    animationImage.enabled = false;
                }
            }
        }
    }
}
