using UnityEngine;
using UnityEngine.SceneManagement;

public class Button00 : MonoBehaviour
{
    public void StartGame()
    {
        // タイマーをリセット
        if (TimerManager.Instance != null)
        {
            TimerManager.Instance.ResetTimer();
        }

        // ゲームシーンへ移動
        SceneManager.LoadScene("Stage1");
    }
}