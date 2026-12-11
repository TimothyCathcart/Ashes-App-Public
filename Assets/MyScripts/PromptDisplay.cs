using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PromptDisplay : MonoBehaviour
{
    public TMP_Text promptTitle;
    public TMP_Text promptIntruction;

    public List<Button> buttonDisplays = new List<Button>();
    public GameObject buttonDisplayPrefab;
    public Transform buttonLayoutGroup;
    public Transform cardStubLayoutGroup;
    public Transform diceReqLayoutGroup;
    public GameObject stubPrefab;
    public GameObject diceReqPrefab;

    public GamePlayPromptState currentState;

    public List<GameActionPreview> gameActionPreviews = new List<GameActionPreview>();
    public List<DiceRequirementDisplay> diceReqPreviews = new List<DiceRequirementDisplay>();

    public RectTransform diceReqLayoutGroupRect;

    public void UpdateDisplay(GamePlayPromptState newPrompt, User newUser)
    {
        currentState = newPrompt;

        promptTitle.text = newPrompt.promptTitle;
        string promptInstructions = newPrompt.menuTitle.text;
        promptInstructions = promptInstructions.Replace("{{", "");
        promptInstructions = promptInstructions.Replace("}}", "");

        promptIntruction.text = promptInstructions;

        if (newPrompt.promptTitle == "Reaction Played")
        {
            promptIntruction.text += " "+GameplayManager.instance.latestData.cardLog[GameplayManager.instance.latestData.cardLog.Count - 1].obj.name;
        }

        int buttonsAlready = buttonDisplays.Count;
        for (int i = buttonsAlready; i < newPrompt.buttons.Count; i++)
        {
            buttonDisplays.Add(Instantiate(buttonDisplayPrefab, buttonLayoutGroup).GetComponent<Button>());
        }
        buttonsAlready = buttonDisplays.Count;
        for (int i = newPrompt.buttons.Count; i < buttonsAlready; i++)
        {
            Button buttonToRemove = buttonDisplays[0];
            buttonDisplays.Remove(buttonToRemove);
            Destroy(buttonToRemove.gameObject);
        }

        for (int i = 0; i < newPrompt.buttons.Count; i++)
        {
            GamePlayButton newButton = newPrompt.buttons[i];

            //Debug.Log(newButton.text);
            Button buttonDisplayScript = buttonDisplays[i].GetComponent<Button>();
            

            if (newButton.text == "{{card}}")
            {
                buttonDisplayScript.GetComponentInChildren<TMP_Text>().text = newButton.card.name;
            }
            else
            {
                buttonDisplayScript.GetComponentInChildren<TMP_Text>().text = newButton.text;
            }

            PromptButton newButtonScript = buttonDisplayScript.GetComponent<PromptButton>();
            newButtonScript.buttonInfo = newButton;
            newButtonScript.user = newUser;


            buttonDisplayScript.interactable = !newButton.disabled;

            if (newButton.text == "Wait" || newButton.timer || newButton.text == "")
            {
                buttonDisplayScript.gameObject.SetActive(false);
            }
            else
            {
                buttonDisplayScript.gameObject.SetActive(true);
            }
        }

        if (newPrompt.promptTitle == "Reaction Played")
        {
            PromptControl newControl = new PromptControl();
            newControl.source = new PromptTargetInfo();
            newControl.source.type = "Reaction Spell";
            newControl.source.imageStub = GameplayManager.instance.latestData.cardLog[GameplayManager.instance.latestData.cardLog.Count -1].obj.imageStub;
            newPrompt.controls.Add(newControl);
        }


        int stubIndex = 0;
        for (int i = 0; i < newPrompt.controls.Count; i++)
        {
            if (newPrompt.controls[i].source != null)
            {
                if (stubIndex >= gameActionPreviews.Count)
                {
                    GameObject newStub = Instantiate(stubPrefab, cardStubLayoutGroup);
                    GameActionPreview newStubScript = newStub.GetComponent<GameActionPreview>();
                    newStubScript.UpdateVisuals(newPrompt.controls[i].source);
                    gameActionPreviews.Add(newStubScript);
                }
                else
                {
                    gameActionPreviews[stubIndex].UpdateVisuals(newPrompt.controls[i].source);
                }
                stubIndex += 1;
            }
            if (newPrompt.controls[i].targets != null)
            {
                foreach (PromptTargetInfo target in newPrompt.controls[i].targets)
                {
                    if (stubIndex >= gameActionPreviews.Count)
                    {
                        GameObject newStub = Instantiate(stubPrefab, cardStubLayoutGroup);
                        GameActionPreview newStubScript = newStub.GetComponent<GameActionPreview>();
                        newStubScript.UpdateVisuals(target);
                        gameActionPreviews.Add(newStubScript);
                    }
                    else
                    {
                        gameActionPreviews[stubIndex].UpdateVisuals(target);
                    }
                    stubIndex += 1;
                }
            }
        }

        List <GameActionPreview> tempActionPreviews = new List<GameActionPreview>(gameActionPreviews);
        for (int i = stubIndex; i < tempActionPreviews.Count; i++)
        {
            gameActionPreviews.Remove(tempActionPreviews[i]);
            Destroy(tempActionPreviews[i].gameObject);
        }

        int reqIndex = 0;
        bool diceReqs = false;
        if (newPrompt.diceReq != null)
        {
            if (newPrompt.diceReq.Count > 0)
            {
                diceReqLayoutGroup.gameObject.SetActive(true);
                diceReqs = true;
            }
            foreach (DiceRequirment req in newPrompt.diceReq)
            {
                if (reqIndex >= diceReqPreviews.Count)
                {
                    GameObject newStub = Instantiate(diceReqPrefab, diceReqLayoutGroup);
                    DiceRequirementDisplay newReqScript = newStub.GetComponent<DiceRequirementDisplay>();
                    newReqScript.UpdateVisuals(req);
                    diceReqPreviews.Add(newReqScript);
                }
                else
                {
                    diceReqPreviews[reqIndex].UpdateVisuals(req);
                }
                reqIndex += 1;
            }
        }
        if (!diceReqs)
        {
            diceReqLayoutGroup.gameObject.SetActive(false);
        }
        List<DiceRequirementDisplay> reqTempPreviews = new List<DiceRequirementDisplay>(diceReqPreviews);
        for (int i = reqIndex; i < reqTempPreviews.Count; i++)
        {
            diceReqPreviews.Remove(reqTempPreviews[i]);
            Destroy(reqTempPreviews[i].gameObject);
        }
        LayoutRebuilder.ForceRebuildLayoutImmediate(diceReqLayoutGroupRect);


        if (GameplayManager.instance.focusedCard != null)
        {
            if (promptTitle.text != GameplayManager.instance.focusedCard.thisCardInfo.name)
            {
                if (!GameplayManager.instance.cardJustPlayedThisDataSet.Contains(GameplayManager.instance.focusedCard.thisCardInfo.name))
                {
                    GameplayManager.instance.focusedCard.animating = false;
                    GameplayManager.instance.focusedCard.focused = false;
                    GameplayManager.instance.focusedCard.animator.SetBool("Highlight", false);
                }
                GameplayManager.instance.focusedCard = null;
            }
        }

        if (GameplayManager.instance.potentialCardPlaying != null)
        {
            if (promptTitle.text == GameplayManager.instance.potentialCardPlaying.thisCardInfo.name)
            {
                GameplayManager.instance.potentialCardPlaying.animating = true;
                GameplayManager.instance.potentialCardPlaying.focused = true;
                GameplayManager.instance.focusedCard = GameplayManager.instance.potentialCardPlaying;
            }
            GameplayManager.instance.potentialCardPlaying = null;
        }
        

    }

    public void TryToFastPlay()
    {
        if (GlobalManager.instance.fastPlay)
        {
            if (GameplayManager.instance.fastPlayCard != null && GameplayManager.instance.tryToFastPlay)
            {
                GamePlayCard fastPlayCardData = GameplayManager.instance.fastPlayCard;
                if (promptTitle.text == fastPlayCardData.name)
                {
                    foreach (Button button in buttonDisplays)
                    {
                        if (button.GetComponentInChildren<TMP_Text>().text.Contains("Play"))
                        {
                            button.GetComponent<PromptButton>().TriggerButton();
                            break;
                        }
                    }
                }
                GameplayManager.instance.tryToFastPlay = false;
                GameplayManager.instance.fastPlayCard = null;
            }
            if (GameplayManager.instance.fastPlayDie != null && GameplayManager.instance.tryToFastPlay)
            {
                GamePlayDie fastPlayDieData = GameplayManager.instance.fastPlayDie;
                if (fastPlayDieData.magic != null && promptTitle.text != null)
                {
                    if (promptTitle.text.Contains(fastPlayDieData.magic))
                    {
                        foreach (Button button in buttonDisplays)
                        {
                            if (button.GetComponentInChildren<TMP_Text>().text.Contains("Dice"))
                            {
                                button.GetComponent<PromptButton>().TriggerButton();
                                break;
                            }
                        }
                    }
                }
                GameplayManager.instance.tryToFastPlay = false;
                GameplayManager.instance.fastPlayDie = null;
            }

            if (promptIntruction.text.Contains("Choose an ability")
                && buttonDisplays.Count == 2)
            {
                if (buttonDisplays[buttonDisplays.Count - 1].GetComponentInChildren<TMP_Text>().text.Contains("Cancel"))
                {
                    buttonDisplays[0].GetComponent<PromptButton>().TriggerButton();
                }
            }
            else if (promptIntruction.text == "Select dice")
            {
                if (buttonDisplays[0].GetComponentInChildren<TMP_Text>().text.Contains("Done"))
                {
                    buttonDisplays[0].GetComponent<PromptButton>().TriggerButton();
                }
            }

        }
        GameplayManager.instance.tryToFastPlay = false;
        GameplayManager.instance.fastPlayDie = null;
        GameplayManager.instance.fastPlayCard = null;
    }

}
