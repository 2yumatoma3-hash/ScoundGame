using UnityEngine;

public class MovingBall : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;

    // 画面外に出たら削除
    [SerializeField] private float destroyViewportY = -0.2f;

    private Camera mainCamera;
    private GameUI gameUI;

    private Vector3 moveDirection;
    private float groundY;


    private void Start()
    {
        // Main Cameraを自動取得
        mainCamera = Camera.main;

        // GameUIを自動取得
        gameUI = FindFirstObjectByType<GameUI>();


        // カメラが見つからなかった場合
        if (mainCamera == null)
        {
            Debug.LogError(
                "Main Cameraが見つかりません！Main CameraのTagをMainCameraにしてください。"
            );

            return;
        }


        // ボールの高さを地面の高さとして使用
        groundY = transform.position.y;


        // 画面の上側の地面位置
        Vector3 upperPosition =
            GetGroundPosition(
                new Vector3(0.5f, 0.8f, 0f)
            );


        // 画面の下側の地面位置
        Vector3 lowerPosition =
            GetGroundPosition(
                new Vector3(0.5f, 0.2f, 0f)
            );


        // 画面上 → 画面下への移動方向
        moveDirection =
            (lowerPosition - upperPosition).normalized;
    }


    private void Update()
    {
        // カメラがなければ何もしない
        if (mainCamera == null)
            return;


        // GameUIがなければ何もしない
        if (gameUI == null)
            return;


        // ゲーム中でなければ停止
        if (!gameUI.IsPlaying)
            return;


        // 移動
        transform.position +=
            moveDirection *
            moveSpeed *
            Time.deltaTime;


        // 現在の画面上の位置
        Vector3 viewportPosition =
            mainCamera.WorldToViewportPoint(
                transform.position
            );


        // 画面の下より外に行ったら削除
        if (viewportPosition.y < destroyViewportY)
        {
            Destroy(gameObject);
        }
    }


    private Vector3 GetGroundPosition(
        Vector3 viewportPosition
    )
    {
        // 念のためカメラがない場合
        if (mainCamera == null)
        {
            return transform.position;
        }


        Ray ray =
            mainCamera.ViewportPointToRay(
                viewportPosition
            );


        Plane groundPlane =
            new Plane(
                Vector3.up,
                new Vector3(
                    0f,
                    groundY,
                    0f
                )
            );


        if (
            groundPlane.Raycast(
                ray,
                out float distance
            )
        )
        {
            return ray.GetPoint(distance);
        }


        return transform.position;
    }
}