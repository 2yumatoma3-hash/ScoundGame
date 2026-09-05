using System.Collections;
using UnityEngine;
using TMPro;

public class GoalSceneUI : MonoBehaviour
{
    [Header("表示する文字")]
    [SerializeField] private TextMeshProUGUI clearMessageText;
    [SerializeField] private TextMeshProUGUI clearTimeText;

    [Header("表示速度")]
    [SerializeField] private float messageDuration = 1.0f;
    [SerializeField] private float timeDuration = 0.8f;

    [Header("文字の大きさ")]
    [SerializeField] private float startScale = 0.5f;
    [SerializeField] private float targetScele = 4f;

    [Header("音")]
    [SerializeField] private AudioSource clearSound;

    private void Start()
    {
        if (clearMessageText != null)
        {
            clearMessageText.text = "ゲームクリア！";

            SetAlpha(clearMessageText, 0f);
            clearMessageText.transform.localScale =
                Vector3.one * startScale;
        }

        if (clearTimeText != null &&
            TimerManager.Instance != null)
        {
            float clearTime =
                TimerManager.Instance.ClearTime;

            clearTimeText.text =
                "クリア時間：" +
                FormatTime(clearTime);

            SetAlpha(clearTimeText, 0f);
            clearTimeText.transform.localScale =
                Vector3.one * startScale;
        }

        StartCoroutine(ShowResult());
    }

    private IEnumerator ShowResult()
    {
        yield return new WaitForSeconds(0.2f);

        // 音を鳴らす
        if (clearSound != null)
        {
            clearSound.Play();
        }

        // おめでとう！を表示
        yield return StartCoroutine(
            ShowText(clearMessageText, messageDuration)
        );

        yield return new WaitForSeconds(0.2f);

        // クリア時間を表示
        yield return StartCoroutine(
            ShowText(clearTimeText, timeDuration)
        );
    }

    private IEnumerator ShowText(
        TextMeshProUGUI text,
        float duration)
    {
        if (text == null)
            yield break;

        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.deltaTime;

            float progress =
                Mathf.Clamp01(timer / duration);

            // 徐々に表示
            SetAlpha(text, progress);

            // 徐々に大きくする
            float scale =
                Mathf.Lerp(startScale, targetScele, progress);

            text.transform.localScale =
                Vector3.one * scale;

            yield return null;
        }

        SetAlpha(text, 1f);
        text.transform.localScale = Vector3.one * targetScele;
    }

    private void SetAlpha(
        TextMeshProUGUI text,
        float alpha)
    {
        Color color = text.color;
        color.a = alpha;
        text.color = color;
    }

    private string FormatTime(float time)
    {
        int minutes =
            Mathf.FloorToInt(time / 60f);

        int seconds =
            Mathf.FloorToInt(time % 60f);

        return string.Format(
            "{0:00}:{1:00}",
            minutes,
            seconds
        );
    }
}

