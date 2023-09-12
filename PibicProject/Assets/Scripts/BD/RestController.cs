using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class RestController : MonoBehaviour
{
    public string WEB_URL = "localhost:3000";
    public string routeLogin = "/login";
    public string routeRegister = "/register";

    #region ########### PUBLIC FUNCTIONS ###########
    public void SendRestGetLogin(string p_email, string p_password, System.Action<Message> callBack)
    {
        Login login = new Login(p_email, p_password);

        //Função REST
        StartCoroutine(LoginGet(WEB_URL, routeLogin, login, callBack));
    }
    public void SendRestPostRegister(string p_email, string p_password, System.Action<Message> callBack)
    {
        Login login = new Login(p_email, p_password);

        //Função REST
        StartCoroutine(RegisterPost(WEB_URL, routeRegister, login, callBack));
    }

    #endregion

    #region ########### LOGIN GET ###########

    public IEnumerator LoginGet(string url, string route, Login loginPlayer, System.Action<Message> callBack)
    {
        string urlNew = string.Format("{0}{1}/{2}/{3}", url, route, loginPlayer.Email, loginPlayer.Password); //"localhost:3000/login/teste@gmail.com/123456";

        Debug.Log(urlNew);

        using (UnityWebRequest www = UnityWebRequest.Get(urlNew))
        {
            yield return www.SendWebRequest();

            if (www.isDone)
            {
                string jsonResult = System.Text.Encoding.UTF8.GetString(www.downloadHandler.data);
                Debug.Log(jsonResult);
                Message msg_res = JsonUtility.FromJson<Message>(jsonResult);
                callBack(msg_res);
            }
        }
    }

    #endregion

    #region ########### REGISTER POST ###########

    public IEnumerator RegisterPost(string url, string route, Login loginPlayer, System.Action<Message> callBack)
    {
        string urlNew = string.Format("{0}{1}", url, route); //"lovalhost:3000/register";

        Debug.Log(urlNew);

        string jsonData = JsonUtility.ToJson(loginPlayer);

        using (UnityWebRequest www = UnityWebRequest.Post(urlNew, jsonData))
        {

            www.SetRequestHeader("Content-Type", "application/json");
            www.uploadHandler.contentType = "application/json";
            www.uploadHandler = new UploadHandlerRaw(System.Text.Encoding.UTF8.GetBytes(jsonData));

            yield return www.SendWebRequest();
            
            if (www.isDone)
            {
                string jsonResult = System.Text.Encoding.UTF8.GetString(www.downloadHandler.data);
                Debug.Log(jsonResult);
                Message msg_res = JsonUtility.FromJson<Message>(jsonResult);
                callBack(msg_res);
            }
        }
       
    }

    #endregion

}
