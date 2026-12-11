using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GlobalManager : MonoBehaviour
{
    public bool useLocalWebsite;
    public bool forceUseInternet;
    public static GlobalManager instance;
    public bool fastPlay;
    public bool animations;
    public void Awake()
    {
        instance = this;
    }

    public void ChangeFastPlay(bool newValue)
    {
        fastPlay = newValue;
    }
    public void ChangeAnimations(bool newValue)
    {
        animations = newValue;
    }
}
