using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Newtonsoft.Json;
using System.Net;
using System.IO;
using System.Runtime.Serialization;
using UnityEngine.Networking;

using System.Text;


public class AshtekiAPIManager : MonoBehaviour
{
    public const string ashtekiLiveWebsiteBaseString = "https://ashteki.com";
    public const string ashtekiLocalWebsiteBaseString = "http://localhost:4000";
    public const string ashtekiLocalWebsiteBaseStringAndroid = "http://192.168.4.27:4000";
    public string currentWebsiteBaseString = "";

    public string storedToken;
    public LoginNamespace.RefreshToken storedRefreshToken;
    public LoginNamespace.User userLoggedIn;

    public static AshtekiAPIManager instance;

    public TMPro.TextMeshProUGUI importDeckFeedback;

    public bool resolvingSavedTokenLogin;
    public bool savedTokeLoginSuccesfull;

    public void Awake()
    {
        instance = this;
    }

    public void Start()
    {
        if (GlobalManager.instance.useLocalWebsite)
        {
            if (!Application.isEditor && Application.platform == RuntimePlatform.Android || (Application.isEditor && GlobalManager.instance.forceUseInternet))
            {
                currentWebsiteBaseString = ashtekiLocalWebsiteBaseStringAndroid;
            }
            else
            {
                currentWebsiteBaseString = ashtekiLocalWebsiteBaseString;
            }
           
        }
        else
        {
            currentWebsiteBaseString = ashtekiLiveWebsiteBaseString;
        }
    }



    public void LoginTrigger(LoginNamespace.RefreshToken savedToken, string username, string password, Action<RootErrorMessage> callbackFailure, Action callbackSuccess)
    {
        StartCoroutine(LoginSequence(savedToken, username, password,
            (requestFailure) =>
            {
                callbackFailure?.Invoke(requestFailure);
            },
            () =>
            {
                callbackSuccess?.Invoke();
            }
            ));
    }

    public void EloTrigger(Action<EloNamespace.EloStatsResponse> callbackSuccess)
    {
        StartCoroutine(PullEloAfterLogin(
        (requestSuccess) =>
        {
            callbackSuccess?.Invoke(requestSuccess);
        }));
    }

    public void ImportDeckTrigger(string importURL)
    {
        StartCoroutine(ImportDeck(
       importURL
       ));
    }
    public void NewGameTrigger()
    {
        //This API is actualy just to pull a list of games
        StartCoroutine(PullGamesAfterLogin());
    }

    IEnumerator LoginSequence(LoginNamespace.RefreshToken savedToken, string username, string password, Action<RootErrorMessage> callbackFailure, Action callbackSuccess)
    {
        RootErrorMessage loginRequestFailure = null;
        LoginNamespace.RootObject loginRequestSuccess = null;
        bool loginFailure = false;
        yield return StartCoroutine(Login(savedToken, username, password,
        (requestSuccess) =>
        {
            loginRequestSuccess = requestSuccess;
        },
        (requestFailure) =>
        {
            loginFailure = true;
            loginRequestFailure = requestFailure;
        }));

        // Check if the login was successful
        if (loginFailure)
        {
            if (loginRequestFailure == null)
            {
                Debug.Log("Post not sent at all");
                callbackFailure?.Invoke(loginRequestFailure);
                yield break;
            }
            else
            {
                Debug.Log(loginRequestFailure.message);
                callbackFailure?.Invoke(loginRequestFailure);
                yield break;
            }
        }
        yield return StartCoroutine(AuthenticateAfterLogin());
        callbackSuccess?.Invoke();

        StartCoroutine(PullDecksAfterLogin("Building Basics", "buildingbasics-decks"));
        StartCoroutine(PullDecksAfterLogin("First Adventure", "firstadventure-decks"));
        StartCoroutine(PullDecksAfterLogin("Adventuring Party", "adventuringparty-decks"));
        StartCoroutine(PullDecksAfterLogin("Pre-cons", "standalone-decks"));
    }

    IEnumerator Login(LoginNamespace.RefreshToken savedToken, string username, string password, Action<LoginNamespace.RootObject> callbackSuccess, Action<RootErrorMessage> callbackFailure)
    {
        if (savedToken != null)
        {
            storedRefreshToken = savedToken;
            resolvingSavedTokenLogin = true;
            savedTokeLoginSuccesfull = false;
            StartCoroutine(GetNewToken(true));
            yield return new WaitUntil(() => resolvingSavedTokenLogin == false);
            if (savedTokeLoginSuccesfull)
            {
                callbackSuccess?.Invoke(null);
            }
            else
            {
                callbackFailure?.Invoke(null);
            }
        }
        else
        {
            WWWForm form = new WWWForm();
            form.AddField("username", username);
            form.AddField("password", password);

            UnityWebRequest request = UnityWebRequest.Post(currentWebsiteBaseString + "/api/account/login", form);

            yield return request.SendWebRequest();
            string response = request.downloadHandler.text;
            //Debug.Log(response);

            RootErrorMessage rootError = JsonConvert.DeserializeObject<RootErrorMessage>(response);

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.Log("POST request failed");
                request.Dispose();
                callbackFailure?.Invoke(null);
                yield break;
            }

            if (rootError.success != true)
            {
                Debug.Log("POST request returned false");
                request.Dispose();
                callbackFailure?.Invoke(rootError);
                yield break;
            }

            Debug.Log("POST request successful");
            // Extract the response from the server

            LoginNamespace.RootObject root = JsonConvert.DeserializeObject<LoginNamespace.RootObject>(response);
            //Debug.Log(response);

            storedToken = root.token;
            storedRefreshToken = root.refreshToken;
            PlayerPrefs.SetString("ashtekiRefreshToken", JsonUtility.ToJson(storedRefreshToken));
            userLoggedIn = root.user;
            request.Dispose();
            // Call the callback with the UnityWebRequest object
            callbackSuccess?.Invoke(root);
        }
    }
    public void AuthenticateAgainTrigger()
    {
        StartCoroutine(AuthenticateAfterLogin());
    }

    IEnumerator AuthenticateAfterLogin()
    {
        //Debug.Log("Authenticating");
        UnityWebRequest request = UnityWebRequest.PostWwwForm(currentWebsiteBaseString + "/api/account/checkauth", "");

        // Add the authorization header with the saved token
        request.SetRequestHeader("Authorization", "Bearer " + storedToken);

        // Send the request and wait for a response
        yield return request.SendWebRequest();

        // Check if there was an error with the request
        if (request.result != UnityWebRequest.Result.Success)
        {
          
            Debug.Log(request.error);
            if (!AshtekiSocket.instance.reconnecting && !resolvingSavedTokenLogin)
            {
                StartCoroutine(GetNewToken(false));
            }
            else;
            {
                resolvingSavedTokenLogin = false;
                savedTokeLoginSuccesfull = false;
            }
        }
        else
        {
            resolvingSavedTokenLogin = false;
            savedTokeLoginSuccesfull = true;
            // Print the response body
            //Debug.Log(request.downloadHandler.text);
            AshtekiSocket.instance.reconnecting = false;
            AshtekiSocket.instance.reconnectingImage.SetActive(false);
        }
        request.Dispose();
    }

    IEnumerator GetNewToken(bool attemptedInitialLogin)
    {
        LoginNamespace.SendTokenBody body = new LoginNamespace.SendTokenBody();
        body.token = storedRefreshToken;
        string tokenJson = JsonUtility.ToJson(body);
        
        byte[] bodyRaw = Encoding.UTF8.GetBytes(tokenJson);

        UnityWebRequest request = new UnityWebRequest(currentWebsiteBaseString + "/api/account/token", "POST");
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");

        yield return request.SendWebRequest();

        string response = request.downloadHandler.text;

        Debug.Log(response);

        if (request.result != UnityWebRequest.Result.Success)
        {
            resolvingSavedTokenLogin = false;
            savedTokeLoginSuccesfull = false;
            //Refresh token out of date
            Debug.Log("POST request failed");
            request.Dispose();
            //LoginUI.instance.loginCanvas.SetActive(true);
            //LoginUI.instance.TryLogin(true);
            yield break;
        }

        Debug.Log("POST request successful");
        // Extract the response from the server

        LoginNamespace.RootObject root = JsonConvert.DeserializeObject<LoginNamespace.RootObject>(response);
        if (!root.success)
        {
            resolvingSavedTokenLogin = false;
            savedTokeLoginSuccesfull = false;
            Debug.Log("Request failure no new token");
            yield break;
        }
        storedToken = root.token;
        if (attemptedInitialLogin)
        {
            userLoggedIn = root.user;
        }
        request.Dispose();
        AuthenticateAgainTrigger();
    }




    IEnumerator PullEloAfterLogin(Action<EloNamespace.EloStatsResponse> callbackSuccess)
    {
        // Create a new request object with the appropriate URL
        UnityWebRequest request = UnityWebRequest.Get(currentWebsiteBaseString+"/api/stats/elo");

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

            
            request.Dispose();
            callbackSuccess?.Invoke(response);
            Debug.Log("Done");

        }
        request.Dispose();
    }

    IEnumerator ImportDeck(string deckURL)
    {
        Debug.Log(deckURL);
        // Remove trailing slashes
        deckURL = deckURL.TrimEnd('/');
        Debug.Log(deckURL);
        // Split the URL by '/'
        string[] parts = deckURL.Split('/');
        Debug.Log(parts.Length);

        // Get the last part of the URL which contains the ID
        if (parts.Length > 3)
        {
            deckURL = parts[parts.Length - 2];
        }
        Debug.Log(deckURL);
        // Remove any leading or trailing spaces
        deckURL = deckURL.Trim();
        Debug.Log(deckURL);

        WWWForm form = new WWWForm();
        form.AddField("uuid", deckURL);

        UnityWebRequest request = UnityWebRequest.Post(currentWebsiteBaseString + "/api/decks", form);
        request.SetRequestHeader("Authorization", "Bearer " + storedToken);

        yield return request.SendWebRequest();
        string response = request.downloadHandler.text;
        Debug.Log(response);
        RootErrorMessage rootError = JsonConvert.DeserializeObject<RootErrorMessage>(response);

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.Log("POST request failed");
            importDeckFeedback.text = "Deck Import Failed";
            StartCoroutine(ClearImportDeckFeedback());
            request.Dispose();
           
            yield break;
        }

        if (rootError.success != true)
        {
            Debug.Log("POST request returned false");
            importDeckFeedback.text = "Deck Import Failed";
            StartCoroutine(ClearImportDeckFeedback());
            request.Dispose();
            yield break;
        }

        Debug.Log("POST request successful");
        // Extract the response from the server
        importDeckFeedback.text = "Deck Imported";
        StartCoroutine(ClearImportDeckFeedback());
        request.Dispose();
        // Call the callback with the UnityWebRequest object
    }

    IEnumerator ClearImportDeckFeedback()
    {
        yield return new WaitForSeconds(4);
        importDeckFeedback.text = "";
    }

    IEnumerator PullGamesAfterLogin()
    {

        // Create a new request object with the appropriate URL
        UnityWebRequest request = UnityWebRequest.Get(currentWebsiteBaseString+"/api/games");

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
            //EloNamespace.EloStatsResponse response = JsonUtility.FromJson<EloNamespace.EloStatsResponse>(responseBody);


            request.Dispose();
            //callbackSuccess?.Invoke(response);
            Debug.Log("Done");

        }
        request.Dispose();
    }



    public IEnumerator PullDecksAfterLogin(string groupName, string pathName, PagingOptions options = null)
    {
        string cacheBuster = System.Guid.NewGuid().ToString();

        // Create a new request object with the appropriate URL
        string url = currentWebsiteBaseString + "/api/" + pathName + "?" + cacheBuster;

        // Append the options as query parameters to the URL
        if (options != null)
        {
            url += "&pageSize=" + options.pageSize.ToString();
            url += "&page=" + options.page.ToString();
            url += "&sort=" + options.sort;
            url += "&sortDir=" + options.sortDir;
        }

        UnityWebRequest request = UnityWebRequest.Get(url);

        // Add the authorization header with the saved token
        request.SetRequestHeader("Authorization", "Bearer " + storedToken);
        request.SetRequestHeader("Content-Type", "application/json");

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
            //Debug.Log(responseBody);
            PulledDecksInfo responseDecks = JsonConvert.DeserializeObject<PulledDecksInfo>(responseBody);

            DeckManager.instance.AddDeckInfo(responseDecks, groupName);

            request.Dispose();
            //callbackSuccess?.Invoke(response);
        }
    }
}

[System.Serializable]
public class PagingOptions
{
    public int pageSize;
    public int page;
    public string sort;
    public string sortDir;
    public DeckFilter[] filter;
}

[System.Serializable]
public class DeckFilter
{
    public string field;
    public string value;
}
