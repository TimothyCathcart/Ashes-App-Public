using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class OptionsMenu : MonoBehaviour
{
    public GameObject options;

    public Toggle animationsToggle;
    public Toggle fastPlayToggle;

    public GameObject concede;
    public GameObject leave;

    public void Start()
    {
        animationsToggle.SetIsOnWithoutNotify(GlobalManager.instance.animations);
        fastPlayToggle.SetIsOnWithoutNotify(GlobalManager.instance.fastPlay);
    }

    public void OpenCloseOptions()
    {
        options.SetActive(!options.activeSelf);
        if (options.activeSelf)
        {
            concede.SetActive(!GameplayManager.instance.spectating);
            leave.SetActive(GameplayManager.instance.spectating);
        }
    }
   
}
