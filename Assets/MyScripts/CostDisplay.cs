using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Text.RegularExpressions;

public class CostDisplay : MonoBehaviour
{
    public TMPro.TextMeshProUGUI textDisplay;

    public Dictionary<string, string> fontSymbols = new Dictionary<string, string>()
{
    {"basic", "" },
    { "discard", "" },
    { "exhaust", "" },
    { "main", "" },
    { "side", "" },
    { "ceremonialclass", "" },
    { "ceremonialpower", "" },
    { "charmclass", "" },
    { "charmpower", "" },
    { "illusionclass", "" },
    { "illusionpower", "" },
    { "naturalclass", "" },
    { "naturalpower", "" },
    { "divineclass", "" },
    { "divinepower", "" },
    { "sympathyclass", "" },
    { "sympathypower", "" },
    { "timeclass", "" },
    { "timeclassprojectphoenix", "" },
    { "timepower", "" },
    { "timepowerprojectphoenix", "" },
    { "redrains", "" }
};
    public void UpdateCostVisual(CostArg cost, User newUser)
    {
        int index = 0;
        foreach (string costStringAbs in cost.costStrings)
        {
            if (index > 0)
            {
                textDisplay.text += "/";
            }
            string costString = costStringAbs;
            costString = costString.Replace("[[", "");
            costString = costString.Replace("]]", "");
            costString = costString.Replace(":", "");
            costString = costString.Replace(" ", "");
            string number = Regex.Match(costString, @"\d+").Value;
            if (number != "")
            {
                if (int.Parse(number) > 1)
                {
                    textDisplay.text += number;
                }
            }
            costString = Regex.Replace(costString,@"\d+", "");
            string X = Regex.Match(costString, "X").Value;
            if (X!= "")
            {
                costString = Regex.Replace(costString, "X", "");
                textDisplay.text += "X";
            }
            textDisplay.text += fontSymbols[costString];
            index += 1;
        }
    }
}
