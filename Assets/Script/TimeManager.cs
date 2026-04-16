using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.Networking;

public class TimeManager : MonoBehaviour
{
    [Header("Text")]
    public Text UserNameText;
    public Text Timer_text;
    public Text Start_Stop_text;
    public Text Result_text;

    [Header("Button")]
    public GameObject StartButton;
    public GameObject StopButton;
    public GameObject ReStartButton;

    private float time;
    private bool isRunning;

    void Start()
    {
        string userName = PlayerPrefs.GetString("UserName", "No Name");
        UserNameText.text = userName + " さん ようこそ！";

        Result_text.text = "";
        Timer_text.text = "Just 5 Second!!";
    }

    void Update()
    {
        if (!isRunning) return;
        time += Time.deltaTime;
    }

    public void StartTimer()
    {
        time = 0f;
        isRunning = true;

        Result_text.text = "";
        Timer_text.text = "Just 5 Second!!";

        Start_Stop_text.text = "Timer Stop!!";
        StartButton.SetActive(false);
        StopButton.SetActive(true);
        ReStartButton.SetActive(false);
    }

    public void StopTimer()
    {
        isRunning = false;

        Timer_text.text = time.ToString("F3");
        Start_Stop_text.text = "Timer Start";

        StartButton.SetActive(false);
        StopButton.SetActive(false);
        ReStartButton.SetActive(true);

        Debug.Log("送信開始: " + time);
        StartCoroutine(SendScore(PlayerPrefs.GetString("UserName"), time));

        TimerCheck();
    }

    public void OnReStartButton()
    {
        StartButton.SetActive(true);
        StopButton.SetActive(false);
        ReStartButton.SetActive(false);
    }

    public void TimerCheck()
    {
        if (time >= 4.95f && time <= 5.05f)
        {
            Result_text.text = "Amazing!!!";
        }
        else if (time > 5f && time < 6f)
        {
            Result_text.text = "Congratulations!!";
        }
        else
        {
            Result_text.text = "Retry";
        }
    }

    IEnumerator SendScore(string userName, float time)
    {
        WWWForm form = new WWWForm();
        form.AddField("user_name", userName);
        form.AddField("time", time.ToString());

        UnityWebRequest request =
            UnityWebRequest.Post(
                "http://localhost/Timer_Game_Unity/save_score.php",
                form
            );

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            Debug.Log("送信成功");
        }
        else
        {
            Debug.LogError("送信失敗: " + request.error);
        }
    }
}