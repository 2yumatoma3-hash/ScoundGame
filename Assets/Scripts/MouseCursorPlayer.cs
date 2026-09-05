using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class MouseCursorPlayer : MonoBehaviour
{
    [Header("参照")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private GameUI gameUI;
    [SerializeField] private MazeManager mazeManager;
    [SerializeField] private GoalButtonTimer goalButtonTimer; // 【追加1】ゴールボタンタイマーの参照

    [Header("当たり判定")]
    [SerializeField] private float hitWidth = 0.5f;
    [SerializeField] private float hitDepth = 0.8f;

    [Header("音")]
    [SerializeField] private AudioSource wallHitSound;
    [SerializeField, Range(0f, 20f)] private float wallHitVolume = 1f;
    [SerializeField] private AudioSource clickSound;
    [SerializeField,Range(0f,40f)] private float clickVolume = 20f;

    [Header("画面揺れ")]
    [SerializeField] private CameraShake cameraShake;

    private bool canMove = false;

    private Vector3 startPosition;
    private float fixedY;
    private BoxCollider boxCollider;


    private void Start()
    {
        startPosition = transform.position;
        fixedY = transform.position.y;

        boxCollider = GetComponent<BoxCollider>();

        boxCollider.center = Vector3.zero;

        boxCollider.size = new Vector3(
            hitWidth,
            0.1f,
            hitDepth
        );
    }


    private void Update()
    {
        // クリック音
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (clickSound != null)
            {
                clickSound.volume = wallHitVolume;
                clickSound.Play();
            }
        }

        if (!canMove)
            return;


        Vector2 mousePosition =
            Mouse.current.position.ReadValue();

        Ray ray =
            mainCamera.ScreenPointToRay(mousePosition);

        if (!Physics.Raycast(ray, out RaycastHit hit))
            return;


        Vector3 targetPosition = hit.point;
        targetPosition.y = fixedY;


        Vector3 halfSize =
            boxCollider.size * 0.5f;

        Collider[] hits =
            Physics.OverlapBox(
                targetPosition,
                halfSize,
                Quaternion.identity
            );


        foreach (Collider col in hits)
        {
            if (col.CompareTag("Wall"))
            {
                HitObstacle();
                return;
            }
        }


        transform.position = targetPosition;
    }


    private void OnTriggerEnter(Collider other)
    {
        if (!canMove)
            return;

        if (other.CompareTag("Ball"))
        {
            HitObstacle();
        }
    }


    private void HitObstacle()
    {
        if (!canMove)
            return;

        // 【追加2】壁や障害物に当たったので、ゴールボタンのタイマーループを止める
        if (goalButtonTimer != null)
        {
            goalButtonTimer.StopTimer();
        }

        StartCoroutine(HitObstacleCoroutine());
    }


    private IEnumerator HitObstacleCoroutine()
    {
        // 操作停止
        canMove = false;


        // 当たった音
        if (wallHitSound != null)
        {
            wallHitSound.volume = wallHitVolume;
            wallHitSound.Play();
        }


        // 画面揺れ
        if (cameraShake != null)
        {
            cameraShake.Shake();
        }


        // 振動が見えるまで待つ
        yield return new WaitForSeconds(0.3f);


        // すべてのBallを削除
        GameObject[] balls =
            GameObject.FindGameObjectsWithTag("Ball");

        foreach (GameObject ball in balls)
        {
            if (ball != null)
            {
                Destroy(ball);
            }
        }


        // 迷路を最初の状態に戻す
        if (mazeManager != null)
        {
            mazeManager.ResetMaze();
        }


        // プレイヤーをスタート地点に戻す
        transform.position = startPosition;


        // パネル表示
        if (gameUI != null)
        {
            gameUI.ShowPanel();
        }
    }


    public void StartMove()
    {
        canMove = true;
    }
}
