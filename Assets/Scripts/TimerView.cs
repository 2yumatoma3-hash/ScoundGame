using TMPro;
using UnityEngine;

public class TimerView : MonoBehaviour
{
    private TMP_Text timerText;

    void Awake()
    {
        // このGameObjectについているTMP_Textを取得
        timerText = GetComponent<TMP_Text>();
    }

    void Update()
    {
        if (timerText == null)
            return;

        if (TimerManager.Instance == null)
            return;

        float time = TimerManager.Instance.RemainingTime;

        int minute = Mathf.FloorToInt(time / 60f);
        int second = Mathf.FloorToInt(time % 60f);

        timerText.text = $"{minute:00}:{second:00}";
    }
}