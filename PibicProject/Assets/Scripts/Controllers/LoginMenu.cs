using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LoginMenu : MonoBehaviour
{
    [Header("Login")]
    public GameObject LoginCanvas;
    public InputField LoginEmail;
    public InputField LoginPassword;
    public Button loginButton;
    public Button NewRegisterButton;

    [Space]
    [Header("Register")]
    public GameObject RegisterCanvas;
    public InputField RegisterEmail;
    public InputField RegisterPassword;
    public InputField RegisterRePassword;
    public Button registerButton;
    public Button backButton;

    [Space]
    [Header("Message")]
    public GameObject MessageCanvas;
    public Text MessageText;
    public Button CloseMessageButton;

    [Space]
    [Header("Canvas")]
    public GameObject NextCanvas;

    [Space]
    [Header("REST")]
    public RestController restScript;

    string menuEmail;
    string menuPassword;


    private void Start()
    {
        LoginEmail.text = "";
        LoginPassword.text = "";

        //Login
        loginButton.onClick.AddListener(ButtonLogin);
        NewRegisterButton.onClick.AddListener(ButtonLoginNewRegister);

        LoginEmail.text = PlayerPrefs.GetString("USER_EMAIL", "");
        LoginPassword.text = PlayerPrefs.GetString("USER_PASSWORD", "");

        //Message
        CloseMessageButton.onClick.AddListener(CloseMessagePanel);

        //Register
        registerButton.onClick.AddListener(ButtonRegister);
        backButton.onClick.AddListener(ButtonRegisterBack);

        MenuActive(LoginCanvas);
    }

    #region ############## FUNCTIONS ##############
    //Função que gerencia o canvas que será ativado
    void MenuActive(GameObject canvas)
    {
        LoginCanvas.gameObject.SetActive(LoginCanvas.name.Equals(canvas.name));
        RegisterCanvas.gameObject.SetActive(RegisterCanvas.name.Equals(canvas.name));
        MessageCanvas.gameObject.SetActive(MessageCanvas.name.Equals(canvas.name));
        NextCanvas.gameObject.SetActive(NextCanvas.name.Equals(canvas.name));
    }

    void GetMessage(Message p_msg)
    {
        if (p_msg.GetMessage() != "")
        {
            MessageText.text = p_msg.GetMessage();
            MessageCanvas.gameObject.SetActive(true);
            return;
        }

        nextCanvas();
    }

    void nextCanvas()
    {
        if (menuEmail != "" && menuPassword != "")
        {
            //Gravar email e senha para preencher automatico
            PlayerPrefs.SetString("USER_EMAIL", menuEmail);
            PlayerPrefs.SetString("USER_PASSWORD", menuPassword);
        }
        else
        {
            Debug.Log("Erro ao tentar salvar o email e senha");
        }

        MenuActive(NextCanvas);
    }

    #endregion

    #region ############## LOGIN ##############
    void ButtonLogin()
    {
        bool err = false;

        string emailTemp = LoginEmail.text;
        string passwordTemp = LoginPassword.text;

        if (emailTemp == "" )
        {
            MessageText.text = "Preencha todos os campos corretamente";
            err = true;
        }

        if (passwordTemp == "")
        {
            MessageText.text = "Preencha todos os campos corretamente";
            err = true;
        }
        if (err == true)
        {
            MessageCanvas.gameObject.SetActive(true);
            return;
        }

        menuEmail = emailTemp;
        menuPassword = passwordTemp;

        //Envio Rest
        loginSend(emailTemp, passwordTemp);

    }

    void ButtonLoginNewRegister()
    {
        MenuActive(RegisterCanvas);
    }
    #endregion

    #region ############## MESSAGE ##############


    void CloseMessagePanel()
    {
        MessageCanvas.SetActive(false);
    }

    #endregion

    #region ############## REGISTER ##############

    void ButtonRegister()
    {
        bool err = false;

        string emailTemp = RegisterEmail.text;
        string passwordTemp = RegisterPassword.text;
        string rePasswordTemp = RegisterRePassword.text;

        if (emailTemp == "")
        {
            MessageText.text = "Preencha todos os campos corretamente";
            err = true;
        }
        if (passwordTemp == "")
        {
            MessageText.text = "Preencha todos os campos corretamente";
            err = true;
        }
        if (rePasswordTemp == "")
        {
            MessageText.text = "Preencha todos os campos corretamente";
            err = true;
        }
        if (passwordTemp != rePasswordTemp)
        {
            MessageText.text = "Preencha todos os campos corretamente";
            err = true;
        }
        if (err)
        {
            MessageCanvas.SetActive(true);
            return;
        }

        menuEmail = emailTemp;
        menuPassword = passwordTemp;

        //Envio Rest
        registerSend(emailTemp, passwordTemp);
    }

    void ButtonRegisterBack()
    {
        MenuActive(LoginCanvas);
    }

    #endregion

    #region ############## REST FUNCTIONS ##############

    void loginSend(string p_email, string p_password)
    {
        restScript.SendRestGetLogin(p_email, p_password, GetMessage);
    }

    void registerSend(string p_email, string p_password)
    {
        restScript.SendRestPostRegister(p_email, p_password, GetMessage);
    }

    #endregion
}
