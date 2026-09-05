using System.Collections;
using UnityEngine;

public class WallTimedMovement : MonoBehaviour
{
    [Header("移動距離")]
    [SerializeField] private float moveDistance = 2f;

    [Header("移動にかかる時間")]
    [SerializeField] private float moveDuration = 0.5f;

    [Header("上に出ている時間")]
    [SerializeField] private float upWaitTime = 0.6f;

    [Header("下に隠れている時間")]
    [SerializeField] private float downWaitTime = 0.6f;

    [Header("最初の状態")]
    [SerializeField] private bool startUp = true;

    private Vector3 upPosition;
    private Vector3 downPosition;


    private void Start()
    {
        // 現在の位置を「上」とする
        upPosition = transform.localPosition;

        // 下の位置を作る
        downPosition =
            upPosition + Vector3.down * moveDistance;


        // 最初の位置
        if (startUp)
        {
            transform.localPosition = upPosition;
        }
        else
        {
            transform.localPosition = downPosition;
        }


        // 自動で動かす
        StartCoroutine(MoveLoop());
    }


    private IEnumerator MoveLoop()
    {
        while (true)
        {
            // =========================
            // 上にいる
            // =========================

            if (startUp)
            {
                yield return new WaitForSeconds(upWaitTime);

                // 下へ
                yield return MoveWall(
                    upPosition,
                    downPosition
                );

                // 下にいる時間
                yield return new WaitForSeconds(downWaitTime);

                // 上へ
                yield return MoveWall(
                    downPosition,
                    upPosition
                );
            }
            else
            {
                // 下にいる
                yield return new WaitForSeconds(downWaitTime);

                // 上へ
                yield return MoveWall(
                    downPosition,
                    upPosition
                );

                // 上にいる時間
                yield return new WaitForSeconds(upWaitTime);

                // 下へ
                yield return MoveWall(
                    upPosition,
                    downPosition
                );
            }
        }
    }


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
                Mathf.Clamp01(
                    time / moveDuration
                );

            // なめらかに動かす
            t = Mathf.SmoothStep(
                0f,
                1f,
                t
            );

            transform.localPosition =
                Vector3.Lerp(
                    from,
                    to,
                    t
                );

            yield return null;
        }

        transform.localPosition = to;
    }
}