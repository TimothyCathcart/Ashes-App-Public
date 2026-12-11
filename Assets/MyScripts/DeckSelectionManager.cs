using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeckSelectionManager : MonoBehaviour
{
    public static DeckSelectionManager instance;
    public GameObject deckSelectUI;
    public void Awake()
    {
        instance = this;
    }
    public string currentDeckTab;
    public GameObject deckSelectionDisplayPrefab;
    public Transform contentTransform;
    public List<DeckInfoSelectionDisplay> displays = new List<DeckInfoSelectionDisplay>();

    public GameLobbyPreview gameSelectingDeckFor;

    public TMPro.TMP_InputField deckImportInputField;
    public TMPro.TextMeshProUGUI deckImportInput;
    public GameLobbyPreview currentLobbyGame;

    public int currentPage;
    public int numberDisplayedOnPage = 3;
    public GameObject nextPageButton;
    public GameObject previousPageButton;
    public void OpenAndPopulate(GameLobbyPreview newLobbyGame)
    {
        currentLobbyGame = newLobbyGame;
        if (currentDeckTab == "My Decks")
        {
            PagingOptions options = new PagingOptions
            {
                pageSize = 10000,
                page = 1,
                sort = "lastUpdated",
                sortDir = "desc",
                //filter = new DeckFilter[] { },
            };
            StartCoroutine(AshtekiAPIManager.instance.PullDecksAfterLogin("My Decks", "decks", options));
        }
        Populate();
    }
    public void Populate()
    {
        if (currentLobbyGame != null)
        {
            gameSelectingDeckFor = currentLobbyGame;
        }
        foreach (DeckInfoSelectionDisplay display in displays)
        {
            Destroy(display.gameObject);
        }
        displays.Clear();

        deckSelectUI.SetActive(true);

        PreConDecksInfo info = DeckManager.instance.GetDecksFromGroup(currentDeckTab);
        if (info != null)
        {
            for (int i = currentPage*numberDisplayedOnPage; i < info.decks.Count && i < (currentPage+1) * numberDisplayedOnPage; i++)
            {
                DeckInfoDeck deck = info.decks[i];
                GameObject newDeckDisplay = Instantiate(deckSelectionDisplayPrefab, contentTransform);
                DeckInfoSelectionDisplay display = newDeckDisplay.GetComponent<DeckInfoSelectionDisplay>();
                display.UpdateDeckDisplay(deck);
                displays.Add(display);
                
            }
            nextPageButton.SetActive(info.decks.Count > (currentPage+1) * numberDisplayedOnPage);
        }
        previousPageButton.SetActive(currentPage > 0);
    }
    public void ChangeTab(string newTab)
    {
        currentPage = 0;
        currentDeckTab = newTab;
        OpenAndPopulate(null);
        
    }

    public void ChangePage(bool next)
    {
        if (next)
        {
            currentPage += 1;
        }
        else
        {
            currentPage -= 1;
        }
        Populate();
    }


    public void SelectedDeck(DeckInfoSelectionDisplay deckSelected)
    {
        deckSelectUI.SetActive(false);
        AshtekiSocket.instance.SelectDeckTrigger(gameSelectingDeckFor.gameInfo, deckSelected.info, currentDeckTab != "My Decks");
    }

    public void Close()
    {
        deckSelectUI.SetActive(false);
    }

    public void ImportDeck()
    {
        AshtekiAPIManager.instance.ImportDeckTrigger(deckImportInput.text);
        deckImportInputField.text = "";
    }
}
