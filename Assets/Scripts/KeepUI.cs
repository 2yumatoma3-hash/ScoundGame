using UnityEngine;
using UnityEngine.SceneManagement; // 【追加】シーン切り替えを検知するために必要

public class KeepUI : MonoBehaviour
{
    private static KeepUI instance;

    private void Awake()
    {
        // 2重に生まれるのを防ぐ
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;

        // シーンを移動してもこのオブジェクト（Canvas）を消さない
        DontDestroyOnLoad(gameObject);

        // 【追加】シーンがロードされたときに自動で呼ばれるイベントを登録
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        // オブジェクト破棄時にイベントを解除
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // 【追加】シーンが切り替わった瞬間に毎回実行される処理
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // タイマーを「隠したいシーンの名前」をここに書く
        // 例: 「Title」や「GameOver」や「Result」など
        if (scene.name == "GameOver" || scene.name == "Title" || scene.name =="Goal")
        {
            // 特定のシーンではCanvasごと非表示にする
            gameObject.SetActive(false);
        }
        else
        {
            // それ以外の普通のステージシーンでは確実に表示する
            gameObject.SetActive(true);
        }
    }
}
