using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Newtonsoft.Json;
using System.Net;
using System.IO;
using System.Runtime.Serialization;
using UnityEngine.Networking;

public class PullAshtekiElo : MonoBehaviour
{
    public string username;
    public string password;

    public string storedToken;
    public LoginNamespace.RefreshToken storedRefreshToken;
    // Start is called before the first frame update
    public void PullElo()
    {
        /*HttpWebRequest request = (HttpWebRequest)WebRequest.Create(String.Format(
            "https://ashteki.com/api/account/login?username={0}&password={1}",
            username,
            password
            ));
        HttpWebResponse response = (HttpWebResponse)request.GetResponse();
        StreamReader reader = new StreamReader(response.GetResponseStream());
        string jsonResponse = reader.ReadToEnd();
        Debug.Log(jsonResponse);
        //WeatherData info = JsonConvert.DeserializeObject<WeatherData>(jsonResponse);*/
    }

    void Start()
    {
        StartCoroutine(Login());
    }

    IEnumerator Login()
    {
        WWWForm form = new WWWForm();
        form.AddField("username", username);
        form.AddField("password", password);

        using (UnityWebRequest www = UnityWebRequest.Post("https://ashteki.com/api/account/login", form))
        {
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.Log("POST request failed");
                yield break;
            }

            Debug.Log("POST request successful");

            // Extract the response from the server
            string response = www.downloadHandler.text;
            LoginNamespace.RootObject root = JsonUtility.FromJson<LoginNamespace.RootObject>(response);
            storedToken = root.token;
            storedRefreshToken = root.refreshToken;
            Debug.Log(response);

            StartCoroutine(AuthenticateAfterLogin());
        }
    }
    IEnumerator AuthenticateAfterLogin()
    {
        UnityWebRequest request = UnityWebRequest.PostWwwForm("https://ashteki.com/api/account/checkauth", "");

        // Add the authorization header with the saved token
        request.SetRequestHeader("Authorization", "Bearer " + storedToken);

        // Send the request and wait for a response
        yield return request.SendWebRequest();

        // Check if there was an error with the request
        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.Log(request.error);
        }
        else
        {
            // Print the response body
            Debug.Log(request.downloadHandler.text);
        }
        StartCoroutine(PullEloAfterLogin());
    }


    IEnumerator PullEloAfterLogin()
    {
        // Create a new request object with the appropriate URL
        UnityWebRequest request = UnityWebRequest.Get("https://ashteki.com/api/stats/elo");

        // Add the authorization header with the saved token
        request.SetRequestHeader("Authorization", "Bearer " + storedToken);

        // Send the request and wait for a response
        yield return request.SendWebRequest();

        // Check if there was an error with the request
        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.Log(request.error);
        }
        else
        {
            // Parse the response body as JSON
            string responseBody = request.downloadHandler.text;

            Debug.Log(responseBody);
            EloNamespace.EloStatsResponse response = JsonUtility.FromJson<EloNamespace.EloStatsResponse>(responseBody);

            // Extract the list of users from the response
            List<EloNamespace.User> userList = response.list;
            
            // Print the list of users
            foreach (EloNamespace.User user in userList)
            {
                string username = user.username;
                float eloRating = user.eloRating;
                Debug.Log($"{username}: {eloRating}");
            }
            Debug.Log("Done");
        }
    }
}
namespace EloNamespace
{
    [System.Serializable]
    public class User
    {
        public string username;
        public float eloRating;
        public int rankedGamesPlayed;
        public long lastRankedGame;
    }

    [System.Serializable]
    public class EloStatsResponse
    {
        public bool success;
        public List<EloNamespace.User> list;
    }
}

namespace LoginNamespace
{
    [Serializable]
    public class UserSettingsOption
    {
        public bool orderForcedAbilities;
        public bool confirmOneClick;
        public bool leftMode;
        public bool compactLayout;
        public int bluffTimer;
        public int alertTimer;
        public bool alwaysGroupTactics;
    }

    [Serializable]
    public class UserSettings
    {
        public string cardSize;
        public string background;
        public string avatar;
        public string customBackground;
        public LoginNamespace.UserSettingsOption optionSettings;
    }

    [Serializable]
    public class User
    {
        public string id;
        public string avatar;
        public string username;
        public string email;
        public LoginNamespace.UserSettings settings;
        public object permissions;
        public bool verified;
        public object[] blockList;
    }

    [Serializable]
    public class RefreshToken
    {
        public string userId;
        public string token;
        public string tokenId;
        public string expiry;
        public string ip;
        public string lastUsed;
        public string _id;
    }

    [Serializable]
    public class RootObject
    {
        public bool success;
        public LoginNamespace.User user;
        public string token;
        public LoginNamespace.RefreshToken refreshToken;
    }

    public class SendTokenBody
    {
        public LoginNamespace.RefreshToken token;
    }

    
}
[Serializable]
public class RootErrorMessage
{
    public bool success;
    public string message;
}