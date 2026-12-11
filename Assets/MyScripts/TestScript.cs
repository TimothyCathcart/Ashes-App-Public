using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using SocketIOClient;
using SocketIOClient.Newtonsoft.Json;
using System.Collections.Specialized;
using Newtonsoft.Json;

public class TestScript : MonoBehaviour
{
    public string json;
    // Start is called before the first frame update
    void Start()
    {
        string json = "{\"messages\":[{\"date\":\"2023-05-19T17:58:17.329Z\",\"message\":{\"alert\":{\"type\":\"info\",\"message\":[{\"name\":\"AshesAppTest1\",\"argType\":\"nonAvatarPlayer\"},\" has connected to the game server\"]}},\"activePlayer\":null},{\"date\":\"2023-05-19T18:56:32.304Z\",\"message\":[{\"name\":\"AshesAppTest2\",\"argType\":\"player\"},\" \",\"Hello world!\"]}]}";
        // Deserialize the modified JSON using RootWrapper
        TestRoot newGameData = JsonConvert.DeserializeObject<TestRoot>(json);

        foreach (GamePlayMessage message in newGameData.messages)
        {
            //foreach (string ob in message.MessageData.complexMessage.messageContent)
            //{
                //Debug.Log(ob);
            //}
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
