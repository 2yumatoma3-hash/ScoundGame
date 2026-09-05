using UnityEngine;
using UnityEngine.SceneManagement;

public class BGMManager : MonoBehaviour
{
    public static BGMManager Instance;

    [Header("BGM")]
    [SerializeField] private AudioSource audioSource;

    [SerializeField] private AudioClip bgm;

    [Header("BGMを止めるシーン")]
    [SerializeField] private string[] stopBGMScenes;


    private void Awake()
    {
        // すでにBGMManagerが存在していたら
        // 新しく作られた方を削除
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // 自分を唯一のBGMManagerにする
        Instance = this;

        // シーンを移動しても残す
        DontDestroyOnLoad(gameObject);

        // シーンが変わったときに呼ばれる
        SceneManager.sceneLoaded += OnSceneLoaded;
    }


    private void Start()
    {
        CheckBGM();
    }


    // =========================
    // シーンが変わったとき
    // =========================

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        CheckBGM();
    }


    // =========================
    // BGMを確認
    // =========================

    private void CheckBGM()
    {
        string sceneName = SceneManager.GetActiveScene().name;

        // BGMを止めるシーンか確認
        foreach (string stopScene in stopBGMScenes)
        {
            if (sceneName == stopScene)
            {
                StopBGM();
                return;
            }
        }

        // それ以外ならBGMを再生
        PlayBGM();
    }


    // =========================
    // BGM再生
    // =========================

    public void PlayBGM()
    {
        if (audioSource == null)
            return;

        if (bgm == null)
            return;

        // すでに同じBGMが鳴っているなら何もしない
        if (audioSource.isPlaying)
            return;

        audioSource.clip = bgm;
        audioSource.loop = true;
        audioSource.Play();
    }


    // =========================
    // BGM停止
    // =========================

    public void StopBGM()
    {
        if (audioSource == null)
            return;

        audioSource.Stop();
    }


    // =========================
    // 終了時
    // =========================

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}