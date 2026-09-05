using UnityEngine;

public class TimedRole : MonoBehaviour
{
    [Header("時間設定")]
    [SerializeField] private float showTime = 2f;   // 出ている時間
    [SerializeField] private float hideTime = 2f;   // 消えている時間

    [Header("移動設定")]
    [SerializeField] private float moveDistance = 2f; // 上下する距離
    [SerializeField] private float moveSpeed = 3f;    // 動く速さ

    private Vector3 startPosition;
    private Vector3 hidePosition;

    private float timer;
    private bool isVisible = true;

    void Start()
    {
        // 最初の位置を保存
        startPosition = transform.position;

        // 消えたときの位置
        hidePosition = startPosition + Vector3.down * moveDistance;

        // 最初は出ている
        timer = showTime;
    }

    void Update()
    {
        timer -= Time.deltaTime;

        // 時間切れ
        if (timer <= 0f)
        {
            if (isVisible)
            {
                // 出ている → 消える
                isVisible = false;
                timer = hideTime;
            }
            else
            {
                // 消えている → 出る
                isVisible = true;
                timer = showTime;
            }
        }

        // 移動
        if (isVisible)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                startPosition,
                moveSpeed * Time.deltaTime
            );
        }
        else
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                hidePosition,
                moveSpeed * Time.deltaTime
            );
        }
    }
}