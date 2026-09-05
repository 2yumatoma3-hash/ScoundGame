using System.Collections;
using UnityEngine;

public class GoalButtonTimer : MonoBehaviour
{
    [Header("ゴールボタン")]
    [SerializeField] private GameObject goalButton;

    [Header("表示時間")]
    [SerializeField] private float showTime = 3f;

    [Header("非表示時間")]
    [SerializeField] private float hideTime = 2f;

    private Coroutine timerCoroutine;


    private void Start()
    {
        // ゲーム開始前は非表示
        goalButton.SetActive(false);
    }


    // スタートボタンから呼ぶ
    public void StartTimer()
    {
        if (timerCoroutine != null)
        {
            StopCoroutine(timerCoroutine);
        }

        timerCoroutine = StartCoroutine(ButtonLoop());
    }


    private IEnumerator ButtonLoop()
    {
        while (true)
        {
            // ゴールボタン表示
            goalButton.SetActive(true);

            // 3秒待つ
            yield return new WaitForSeconds(showTime);

            // ゴールボタン非表示
            goalButton.SetActive(false);

            // 2秒待つ
            yield return new WaitForSeconds(hideTime);
        }
    }


    // 必要になったとき用
    public void StopTimer()
    {
        if (timerCoroutine != null)
        {
            StopCoroutine(timerCoroutine);
            timerCoroutine = null;
        }

        goalButton.SetActive(false);
    }
}