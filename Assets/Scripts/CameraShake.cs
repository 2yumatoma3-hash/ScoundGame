using UnityEngine;
using System.Collections;

public class CameraShake : MonoBehaviour
{
    [Header("画面揺れ")]
    [SerializeField] private float duration = 0.3f;
    [SerializeField] private float strength = 0.3f;

    [Header("赤いパネル")]
    [SerializeField] private GameObject redPanel;
    [SerializeField] private float redPanelDelay = 0.1f;
    [SerializeField] private float redPanelDuration = 0.3f;

    private Vector3 startPosition;

    private void Start()
    {
        startPosition = transform.localPosition;

        // 最初は赤パネルを非表示
        if (redPanel != null)
        {
            redPanel.SetActive(false);
        }
    }

    public void Shake()
    {
        StartCoroutine(ShakeCoroutine());
    }

    private IEnumerator ShakeCoroutine()
    {
        float timer = 0f;

        // 少し揺れてから赤パネルを表示
        yield return new WaitForSeconds(redPanelDelay);

        if (redPanel != null)
        {
            redPanel.SetActive(true);
        }

        float redTimer = 0f;

        while (timer < duration)
        {
            Vector3 randomPosition =
                Random.insideUnitSphere * strength;

            transform.localPosition =
                startPosition + randomPosition;

            timer += Time.deltaTime;

            // 赤パネルを表示する時間
            if (redPanel != null && redTimer < redPanelDuration)
            {
                redTimer += Time.deltaTime;

                if (redTimer >= redPanelDuration)
                {
                    redPanel.SetActive(false);
                }
            }

            yield return null;
        }

        // 念のため消す
        if (redPanel != null)
        {
            redPanel.SetActive(false);
        }

        transform.localPosition = startPosition;
    }
}