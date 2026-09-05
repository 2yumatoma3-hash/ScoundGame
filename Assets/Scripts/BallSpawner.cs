using UnityEngine;

public class BallSpawner : MonoBehaviour
{
    [Header("参照")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private GameUI gameUI;
    [SerializeField] private GameObject ballPrefab;


    [Header("生成設定")]

    // 何秒ごとにボールを生成するか
    [SerializeField] private float spawnInterval = 1f;

    // 地面の高さ
    [SerializeField] private float groundY = 0.1f;

    // ボールを生成するX座標の最小値
    [SerializeField] private float minSpawnX = -21.0526f;

    // ボールを生成するX座標の最大値
    [SerializeField] private float maxSpawnX = 19.4474f;


    // 生成用タイマー
    private float timer;


    private void Update()
    {
        // ゲーム中以外は生成しない
        if (gameUI == null || !gameUI.IsPlaying)
            return;


        // タイマーを進める
        timer += Time.deltaTime;


        // 指定時間になったら生成
        if (timer >= spawnInterval)
        {
            SpawnBall();

            // タイマーをリセット
            timer = 0f;
        }
    }


    private void SpawnBall()
    {
        // 指定した範囲でX座標をランダムに決める
        float randomX = Random.Range(
            minSpawnX,
            maxSpawnX
        );


        // 画面の少し上の位置を取得
        Vector3 viewportPosition =
            new Vector3(
                0.5f,
                1.1f,
                0f
            );


        // カメラからRayを飛ばす
        Ray ray =
            mainCamera.ViewportPointToRay(
                viewportPosition
            );


        // 地面を作る
        Plane groundPlane =
            new Plane(
                Vector3.up,
                new Vector3(
                    0f,
                    groundY,
                    0f
                )
            );


        // Rayが地面に当たった場合
        if (
            groundPlane.Raycast(
                ray,
                out float distance
            )
        )
        {
            // 地面との交点
            Vector3 spawnPosition =
                ray.GetPoint(distance);


            // X座標だけランダムな位置に変更
            spawnPosition.x = randomX;


            // ボールを生成
            Instantiate(
                ballPrefab,
                spawnPosition,
                Quaternion.identity
            );
        }
    }
}