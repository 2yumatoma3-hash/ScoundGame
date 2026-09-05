
using System.Collections;
using UnityEngine;
using TMPro;

public class GameOverSceneUI : MonoBehaviour
{
    [Header("表示する文字")]
    [SerializeField] private TextMeshProUGUI gameOverText;
    [SerializeField] private TextMeshProUGUI reasonText;

    [Header("表示速度")]
    [SerializeField] private float gameOverDuration = 1.0f;
    [SerializeField] private float reasonDuration = 0.8f;

    [Header("GAME OVERの大きさ")]
    [SerializeField] private float gameOverStartScale = 0.75f;
    [SerializeField] private float gameOverTargetScale = 4.0f;

    [Header("理由の大きさ")]
    [SerializeField] private float reasonStartScale = 0.75f;
    [SerializeField] private float reasonTargetScale = 1.0f;

    [Header("音楽")]
    [SerializeField] private AudioSource gameOverMusic;

    private void Start()
    {
        // GAME OVER
        if (gameOverText != null)
        {
            gameOverText.text = "GAME OVER";

            SetAlpha(gameOverText, 0f);

            gameOverText.transform.localScale =
                Vector3.one * gameOverStartScale;
        }

        // 理由
        if (reasonText != null)
        {
            reasonText.text = "時間切れ！";

            SetAlpha(reasonText, 0f);

            reasonText.transform.localScale =
                Vector3.one * reasonStartScale;
        }

        StartCoroutine(ShowGameOver());
    }

    private IEnumerator ShowGameOver()
    {
        // ゲームオーバー音楽開始
        if (gameOverMusic != null)
        {
            gameOverMusic.Play();
        }

        // GAME OVER表示
        yield return StartCoroutine(
            ShowText(
                gameOverText,
                gameOverDuration,
                gameOverStartScale,
                gameOverTargetScale
            )
        );

        // 少し待つ
        yield return new WaitForSeconds(0.2f);

        // 理由表示
        yield return StartCoroutine(
            ShowText(
                reasonText,
                reasonDuration,
                reasonStartScale,
                reasonTargetScale
            )
        );
    }

    private IEnumerator ShowText(
        TextMeshProUGUI text,
        float duration,
        float startScale,
        float targetScale)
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
                Mathf.Lerp(
                    startScale,
                    targetScale,
                    progress
                );

            text.transform.localScale =
                Vector3.one * scale;

            yield return null;
        }

        // 最終状態
        SetAlpha(text, 1f);

        text.transform.localScale =
            Vector3.one * targetScale;
    }

    private void SetAlpha(
        TextMeshProUGUI text,
        float alpha)
    {
        Color color = text.color;
        color.a = alpha;
        text.color = color;
    }
}

