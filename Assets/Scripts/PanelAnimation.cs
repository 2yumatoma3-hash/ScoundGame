using UnityEngine;
using System.Collections;

public class PanelAnimation : MonoBehaviour
{
    [Header("移動する距離")]
    [SerializeField] private float moveDistance = 2f;

    [Header("移動時間")]
    [SerializeField] private float moveTime = 0.5f;

    private Vector3 startPosition;
    private Coroutine currentAnimation;

    private void Awake()
    {
        startPosition = transform.localPosition;
    }

    // パネルを下に沈める
    public void HidePanel()
    {
        PlayAnimation(startPosition + Vector3.down * moveDistance);
    }

    // パネルを下から出す
    public void ShowPanel()
    {
        PlayAnimation(startPosition);
    }

    // 初期位置に戻す
    public void ResetPanel()
    {
        if (currentAnimation != null)
        {
            StopCoroutine(currentAnimation);
        }

        transform.localPosition = startPosition;
    }

    private void PlayAnimation(Vector3 targetPosition)
    {
        if (currentAnimation != null)
        {
            StopCoroutine(currentAnimation);
        }

        currentAnimation = StartCoroutine(MovePanel(targetPosition));
    }

    private IEnumerator MovePanel(Vector3 targetPosition)
    {
        Vector3 start = transform.localPosition;
        float elapsed = 0f;

        while (elapsed < moveTime)
        {
            elapsed += Time.deltaTime;

            float t = elapsed / moveTime;

            // なめらかな動き
            t = t * t * (3f - 2f * t);

            transform.localPosition = Vector3.Lerp(
                start,
                targetPosition,
                t
            );

            yield return null;
        }

        transform.localPosition = targetPosition;
        currentAnimation = null;
    }
}