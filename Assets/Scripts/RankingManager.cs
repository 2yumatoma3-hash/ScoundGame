using UnityEngine;
using System.Collections.Generic;

public class RankingManager : MonoBehaviour
{
    public static RankingManager Instance;

    private const int MAX_RANKING_COUNT = 3;

    private List<float> rankingList = new List<float>();


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        LoadRanking();
    }


    // ランキングを読み込む
    public void LoadRanking()
    {
        rankingList.Clear();

        for (int i = 0; i < MAX_RANKING_COUNT; i++)
        {
            float savedTime =
                PlayerPrefs.GetFloat(
                    "Rank_" + i,
                    9999f
                );

            rankingList.Add(savedTime);
        }
    }


    // 新しいクリア時間を保存
    public void SaveNewScore(float clearTime)
    {
        rankingList.Add(clearTime);

        // 短い時間が上位
        rankingList.Sort();


        // 3位より下を削除
        while (rankingList.Count > MAX_RANKING_COUNT)
        {
            rankingList.RemoveAt(
                rankingList.Count - 1
            );
        }


        // 保存
        for (int i = 0; i < MAX_RANKING_COUNT; i++)
        {
            PlayerPrefs.SetFloat(
                "Rank_" + i,
                rankingList[i]
            );
        }

        PlayerPrefs.Save();
    }


    // ★ランキングを全部リセット
    public void ResetRanking()
    {
        // 保存されているランキングを削除
        for (int i = 0; i < MAX_RANKING_COUNT; i++)
        {
            PlayerPrefs.DeleteKey("Rank_" + i);
        }

        PlayerPrefs.Save();

        // メモリ上のランキングも初期化
        rankingList.Clear();

        for (int i = 0; i < MAX_RANKING_COUNT; i++)
        {
            rankingList.Add(9999f);
        }

        Debug.Log("ランキングをリセットしました");
    }


    // ランキングを取得
    public float GetRank(int index)
    {
        if (index < 0 ||
            index >= rankingList.Count)
        {
            return 9999f;
        }

        return rankingList[index];
    }


    public string FormatTime(float time)
    {
        if (time >= 9999f)
        {
            return "--:--";
        }

        int minutes =
            Mathf.FloorToInt(time / 60f);

        int seconds =
            Mathf.FloorToInt(time % 60f);

        return string.Format(
            "{0:00}:{1:00}",
            minutes,
            seconds
        );
    }
}