using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
using Newtonsoft.Json;
using System.Net;
using System.IO;
using System.Runtime.Serialization;
using UnityEngine.Networking;


public class AshesLiveAPI : MonoBehaviour
{
    public static AshesLiveAPI instance;

    public const string ashesLiveWebsiteBaseString = "https://cdn.ashes.live/images/cards/";

    public List<CashedCardArt> cashedArt = new List<CashedCardArt>();

    public List<GamePlayCardData> allCardsData = new List<GamePlayCardData>();

    public void Awake()
    {
        instance = this;
    }

    public void Start()
    {
        string filePath = "all-cards";

        // Load the text asset from the "Resources" folder
        TextAsset textAsset = Resources.Load<TextAsset>(filePath);

        if (textAsset != null)
        {
            // Read the contents of the file as a string
            string fileContents = textAsset.text;

            RootAllCardData root = JsonConvert.DeserializeObject<RootAllCardData>(fileContents);
            allCardsData = root.results;
            Debug.Log(allCardsData.Count);
        }
        else
        {
            Debug.LogError("Failed to load file: " + filePath);
        }
    }

    public void SetSpriteFromStub(Image target, string imageStub)
    {
        Texture2D texture = null;
        foreach (CashedCardArt art in cashedArt)
        {
            if (art.stub == imageStub)
            {
                texture = art.tex;
                break;
            }
        }
        if (texture == null)
        {
            StartCoroutine(PullImage(target, imageStub));
        }
        else
        {
            target.sprite = Sprite.Create(texture, new Rect(0.0f, 0.0f, texture.width, texture.height), new Vector2(0.5f, 0.5f), 100.0f);
        }
    }
    IEnumerator PullImage(Image target, string imageStub)
    {
        Texture2D texture = null;
        foreach (CashedCardArt art in cashedArt)
        {
            if (art.stub == imageStub)
            {
                texture = art.tex;
                break;
            }
        }
        if (texture == null)
        {
            UnityWebRequest www = UnityWebRequestTexture.GetTexture(ashesLiveWebsiteBaseString + imageStub + ".jpg");

            yield return www.SendWebRequest();

            //Debug.Log(ashesLiveWebsiteBaseString + imageStub + ".jpg");
            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.Log(www.error);
            }
            else
            {
                texture = ((DownloadHandlerTexture)www.downloadHandler).texture;
            }
            cashedArt.Add(
                new CashedCardArt
                {
                    stub = imageStub,
                    tex = texture
                }
                );
        }
        if (target != null && texture != null)
        {
            target.sprite = Sprite.Create(texture, new Rect(0.0f, 0.0f, texture.width, texture.height), new Vector2(0.5f, 0.5f), 100.0f);
        }
    }
}
public class CashedCardArt
{
    public string stub;
    public Texture2D tex;
}

public class RootAllCardData
{
    public int count;
    public List<GamePlayCardData> results;
}

