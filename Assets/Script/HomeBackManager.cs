using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;
using System;
using UnityEngine.SceneManagement;

public class HomeBackManager : MonoBehaviour
{
    public Button HomeBackButton;

    public void OnHomeButton()
    {
        SceneManager.LoadScene("TitleScene");
    }

    public void StartTimer()
    {
        HomeBackButton.interactable = false;
    }

    public void StopTimer()
    {
        HomeBackButton.interactable = true;
    }
}
