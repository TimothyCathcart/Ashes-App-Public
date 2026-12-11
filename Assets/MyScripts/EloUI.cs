using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class EloUI : MonoBehaviour
{
    public static EloUI instance;

    public TMP_Text eloDisplayText;

    public void Awake()
    {
        instance = this;
    }
    public void DisplayElo()
    {
        AshtekiAPIManager.instance.EloTrigger(
            (returnEloInfo) =>
        {
            // Extract the list of users from the response
            List<EloNamespace.User> userList = returnEloInfo.list;

            string displayText = "";
            // Print the list of users
            foreach (EloNamespace.User user in userList)
            {
                string username = user.username;
                float eloRating = user.eloRating;
                displayText += $"{username}: {eloRating}"+ "\n";
                //Debug.Log($"{username}: {eloRating}");
            };
            eloDisplayText.text = displayText;
        });
    }
}
