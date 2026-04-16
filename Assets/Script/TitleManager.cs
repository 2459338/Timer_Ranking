using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;
using System;
using UnityEngine.SceneManagement;

public class TitleManager:MonoBehaviour
{
    public InputField nameInputField;
    public Button startButton;

    private void Start()
    {
        //最初はスタート不可
        startButton.interactable = false;

        //入力が変わる度チェック

        nameInputField.onValueChanged.AddListener(OnNameChanged);
        nameInputField.onEndEdit.AddListener(OnNameChanged);

    }

    void OnNameChanged(string input)
    {
        //空でなければスタート可
        startButton.interactable = !string.IsNullOrWhiteSpace(input);
    }

    public void OnStartButton()
    {
        //ユーザーネームを保存
        PlayerPrefs.SetString("UserName", nameInputField.text);
        PlayerPrefs.Save();
        SceneManager.LoadScene("MainGame");
    }
}
