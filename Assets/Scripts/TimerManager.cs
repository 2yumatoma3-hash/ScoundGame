using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TimerManager : MonoBehaviour
{
    public static TimerManager Instance;

    [Header("タイマー設定")]
    [SerializeField] private float timeLimit = 60f;

    [Header("タイマーUI")]
    [SerializeField] private Image timerCircle;

    [Header("ゲームオーバー音")]
    [SerializeField] private AudioSource gameOverSound;

    private float currentTime;
    private bool isTimeUp = false;
    private bool isStopped = false;

    // 残り時間
    public float RemainingTime => currentTime;

    // クリア時間
    public float ClearTime => timeLimit - currentTime;


    private void Awake()
    {
        // すでに存在していたら新しい方を削除
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // シーン移動しても残す
        DontDestroyOnLoad(gameObject);
    }


    private void Start()
    {
        currentTime = timeLimit;

        UpdateTimerUI();
    }


    private void Update()
    {
        // 時間切れ・停止中
        if (isTimeUp || isStopped)
            return;

        // 時間を減らす
        currentTime -= Time.deltaTime;

        if (currentTime <= 0f)
        {
            currentTime = 0f;
            isTimeUp = true;

            UpdateTimerUI();

            GameOver();

            return;
        }

        UpdateTimerUI();
    }


    private void UpdateTimerUI()
    {
        if (timerCircle != null)
        {
            timerCircle.fillAmount = currentTime / timeLimit;
        }
    }


    // =========================
    // タイマー停止
    // =========================

    public void StopTimer()
    {
        isStopped = true;
    }


    // =========================
    // タイマー再開
    // =========================

    public void StartTimer()
    {
        if (isTimeUp)
            return;

        isStopped = false;
    }


    // =========================
    // タイマーリセット
    // =========================

    public void ResetTimer()
    {
        currentTime = timeLimit;

        isTimeUp = false;
        isStopped = false;

        UpdateTimerUI();
    }


    // =========================
    // ゲームオーバー
    // =========================

    private void GameOver()
    {
        if (gameOverSound != null)
        {
            gameOverSound.Play();

            StartCoroutine(LoadGameOverAfterSound());
        }
        else
        {
            SceneManager.LoadScene("GameOver");
        }
    }


    private IEnumerator LoadGameOverAfterSound()
    {
        yield return new WaitForSeconds(
            gameOverSound.clip.length
        );

        SceneManager.LoadScene("GameOver");
    }
}
