using UnityEngine;
using System.Collections;

public class WallAnimation : MonoBehaviour
{
    [Header("移動設定")]
    [SerializeField] private float moveDistance = 2f;
    [SerializeField] private float moveDuration = 1f;

    [Header("初期状態")]
    [SerializeField] private bool startHidden = false;

    private Vector3 startPosition;
    private Coroutine animationCoroutine;


    private void Awake()
    {
        startPosition = transform.localPosition;

        if (startHidden)
        {
            transform.localPosition =
                startPosition + Vector3.down * moveDistance;
        }
    }


    // 壁を下に沈める
    public void HideWall()
    {
        StartMove(
            startPosition + Vector3.down * moveDistance
        );
    }


    // 壁を下から出す
    public void ShowWall()
    {
        StartMove(startPosition);
    }


    // 移動開始
    private void StartMove(Vector3 targetPosition)
    {
        if (animationCoroutine != null)
        {
            StopCoroutine(animationCoroutine);
        }

        animationCoroutine =
            StartCoroutine(
                MoveWall(
                    transform.localPosition,
                    targetPosition
                )
            );
    }


    // 壁を動かす
    private IEnumerator MoveWall(
        Vector3 from,
        Vector3 to
    )
    {
        float time = 0f;

        while (time < moveDuration)
        {
            time += Time.deltaTime;

            float t =
                Mathf.Clamp01(time / moveDuration);

            // 滑らかに動かす
            t = Mathf.SmoothStep(0f, 1f, t);

            transform.localPosition =
                Vector3.Lerp(from, to, t);

            yield return null;
        }

        transform.localPosition = to;

        animationCoroutine = null;
    }


    // 迷路を最初の状態に戻す
    public void ResetWall()
    {
        if (animationCoroutine != null)
        {
            StopCoroutine(animationCoroutine);
            animationCoroutine = null;
        }

        if (startHidden)
        {
            transform.localPosition =
                startPosition +
                Vector3.down * moveDistance;
        }
        else
        {
            transform.localPosition =
                startPosition;
        }
    }
}