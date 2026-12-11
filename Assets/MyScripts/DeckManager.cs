using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json;

public class DeckManager : MonoBehaviour
{
    public static DeckManager instance;

    public List<PreConDecksInfo> allPreconGroups = new List<PreConDecksInfo>();

    public void Awake()
    {
        instance = this;
    }

    public PreConDecksInfo GetDecksFromGroup(string groupName)
    {
        foreach (PreConDecksInfo group in allPreconGroups)
        {
            if(group.groupName == groupName)
            {
                return group;
            }
        }
        return null;
    }

    // Start is called before the first frame update
    void Start()
    {
        //PopulatePreConGroup("Building Basics", "building-basics");
        //PopulatePreConGroup("First Adventure", "first-adventure");
        //PopulatePreConGroup("Adventuring Party", "precon-aparty");
        //PopulatePreConGroup("Pre-cons", "precon-core");
    }

    //Depreciated in favour of pulling info from server
    public void PopulatePreConGroup(string groupName,string filePath)
    {
        PreConDecksInfo newGroup = new PreConDecksInfo();
        newGroup.groupName = groupName;

        // Load the text asset from the "Resources" folder
        TextAsset textAsset = Resources.Load<TextAsset>(filePath);

        if (textAsset != null)
        {
            // Read the contents of the file as a string
            string fileContents = textAsset.text;

            List<DeckInfoDeck> root = JsonConvert.DeserializeObject<List<DeckInfoDeck>>(fileContents);
            newGroup.decks = root;
        }
        else
        {
            Debug.LogError("Failed to load file: " + filePath);
        }
        allPreconGroups.Add(newGroup);
    }

    public void AddDeckInfo(PulledDecksInfo newInfo, string groupName)
    {
        bool alreadyLoaded = false;
        foreach (PreConDecksInfo info in allPreconGroups)
        {
            if (info.groupName == groupName)
            {
                //Debug.Log(info.decks.Count);
                info.decks = newInfo.decks;
                alreadyLoaded = true;
                break;
            }
        }
        if (!alreadyLoaded)
        {
            PreConDecksInfo newGroup = new PreConDecksInfo();
            newGroup.groupName = groupName;
            newGroup.decks = newInfo.decks;
            //Debug.Log(newInfo.decks);
            allPreconGroups.Add(newGroup);
        }
        if (groupName == "My Decks")
        {
            DeckSelectionManager.instance.Populate();
        }
    }
}


public class DeckInfoDicePool
{
    public string magic { get; set; }
    public int count { get; set; }
}

public class DeckInfoCard
{
    public string id { get; set; }
    public int count { get; set; }
}


public class DeckInfoDeck
{
    public string _id { get; set; }
    public float precon_id { get; set; }
    public float precon_group { get; set; }
    public string name { get; set; }
    public List<DeckInfoCard> phoenixborn { get; set; }
    public List<DeckInfoDicePool> dicepool { get; set; }
    public List<DeckInfoCard> cards { get; set; }
    public List<DeckInfoCard> conjurations { get; set; }
    public string? mode { get; set; }
    public string? notes { get; set; }
    public System.DateTime lastUpdated { get; set; }
    public System.DateTime created { get; set; }
    public string? ashesLiveUuid { get; set; }
    public System.DateTime? ashesLiveModified { get; set; }
}


public class PreConDecksInfo
{
    public string groupName;
    public List<DeckInfoDeck> decks { get; set; }
}

public class PulledDecksInfo
{
    public bool success { get; set; }

    public int numDecks { get; set; }
    public List<DeckInfoDeck> decks { get; set; }
}