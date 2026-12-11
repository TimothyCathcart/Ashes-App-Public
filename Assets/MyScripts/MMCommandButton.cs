using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MMCommandButton : MonoBehaviour
{
    public TMPro.TextMeshProUGUI text;
    public ManualCommand command;
    public void Click()
    {
        GameplayManager.instance.ManualModeCommandClicked(command);
    }
}
