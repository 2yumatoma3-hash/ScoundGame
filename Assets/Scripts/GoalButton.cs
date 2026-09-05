
using UnityEngine;
using UnityEngine.SceneManagement;

public class GoalButton : MonoBehaviour
{
    private bool isGoal = false;

    public void Goal()
    {
        // 二重クリック防止
        if (isGoal)
            return;

        isGoal = true;

        // タイマー停止
        if (TimerManager.Instance != null)
        {
            TimerManager.Instance.StopTimer();
        }

        // クリア時間を取得
        float clearTime = 0f;

        if (TimerManager.Instance != null)
        {
            clearTime = TimerManager.Instance.ClearTime;
        }

        // ランキング保存
        if (RankingManager.Instance != null)
        {
            RankingManager.Instance.SaveNewScore(clearTime);
        }

        // Goalシーンへ移動
        SceneManager.LoadScene("Goal");
    }
}

