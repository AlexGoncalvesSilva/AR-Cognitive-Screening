using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class REST : MonoBehaviour
{
    public string WEB_URL;
    public string routePlayer = "player";
    public string paramsName = "";

    void Start()
    {
        StartCoroutine(Get(WEB_URL, routePlayer, paramsName, GetPlayers));

        Player player = new Player();
        player.name = "PlayerTest2";
        player.score = 5;

        //StartCoroutine(Post(WEB_URL,routePlayer, player));
        //StartCoroutine(Put(WEB_URL, routePlayer, paramsName, player));
        //StartCoroutine(Delete(WEB_URL, routePlayer, paramsName));
    }

    public IEnumerator Get(string url, string route, string param, System.Action<PlayerList> callBack)
    {
        string urlNew = string.Format("{0}{1}{2}", url, route, param);

        using (UnityWebRequest www = UnityWebRequest.Get(urlNew))
        {
            yield return www.SendWebRequest();

            if (www.isNetworkError)
            {
                Debug.Log(www.error);
            }
            else
            {
                if (www.isDone)
                {
                    string jsonResult = System.Text.Encoding.UTF8.GetString(www.downloadHandler.data);

                    PlayerList playerList = JsonUtility.FromJson<PlayerList>("{\"players\":" + jsonResult + "}"); 

                    callBack(playerList);

                    //Debug.Log(jsonResult);
                }
            }
        }
    }

    public IEnumerator Post(string url, string route, Player newPlayer)
    {
        string urlNew = string.Format("{0}{1}", url, route);

        string jsonData = JsonUtility.ToJson(newPlayer);

        using (UnityWebRequest www = UnityWebRequest.Post(urlNew, jsonData))
        {
            www.SetRequestHeader("Content-Type", "application/json");
            www.uploadHandler.contentType = "application/json";
            www.uploadHandler = new UploadHandlerRaw(System.Text.Encoding.UTF8.GetBytes(jsonData));

            yield return www.SendWebRequest();

            if (www.isNetworkError)
            {
                Debug.Log(www.error);
            }
            else
            {
                if (www.isDone)
                {
                    string jsonResult = System.Text.Encoding.UTF8.GetString(www.downloadHandler.data);

                    Debug.Log(jsonResult);
                }
            }

        }
    }

    public IEnumerator Put(string url, string route, string param, Player newPlayer)
    {
        string urlNew = string.Format("{0}{1}{2}", url, route, param);

        string jsonData = JsonUtility.ToJson(newPlayer);

        using (UnityWebRequest www = UnityWebRequest.Put(urlNew, jsonData))
        {
            www.SetRequestHeader("Content-Type", "application/json");
            www.uploadHandler.contentType = "application/json";
            www.uploadHandler = new UploadHandlerRaw(System.Text.Encoding.UTF8.GetBytes(jsonData));

            yield return www.SendWebRequest();

            if (www.isNetworkError)
            {
                Debug.Log(www.error);
            }
            else
            {
                if (www.isDone)
                {
                    string jsonResult = System.Text.Encoding.UTF8.GetString(www.downloadHandler.data);

                    Debug.Log(jsonResult);
                }
            }

        }
    }

    public IEnumerator Delete(string url, string route, string param)
    {
        string urlNew = string.Format("{0}{1}{2}", url, route, param);

        using (UnityWebRequest www = UnityWebRequest.Delete(urlNew))
        {
            yield return www.SendWebRequest();

            if (www.isNetworkError)
            {
                Debug.Log(www.error);
            }
            else
            {
                if (www.isDone)
                {
                    Debug.Log(www.responseCode);
                }
            }
        }
    }

    void GetPlayers(PlayerList playerList)
    {
        foreach (Player player in playerList.players) 
        {
            Debug.Log("Player Name: " + player.name + "\r\nScore: " + player.score);
        }
    }

}
