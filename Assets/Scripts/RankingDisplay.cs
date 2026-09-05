using UnityEngine;
using TMPro;

public class RankingDisplay : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI[] rankTexts;


    private void Start()
    {
        ShowRanking();
    }


    // ★ランキングを画面に表示
    public void ShowRanking()
    {
        if (RankingManager.Instance == null)
        {
            return;
        }

        for (int i = 0; i < rankTexts.Length; i++)
        {
            float time = RankingManager.Instance.GetRank(i);

            if (time >= 9999f)
            {
                rankTexts[i].text =
                    $"{i + 1}位：--:--";
            }
            else
            {
                rankTexts[i].text =
                    $"{i + 1}位：" +
                    RankingManager.Instance.FormatTime(time);
            }
        }
    }


    // ★リセットボタンから呼ぶ
    public void ResetRankingButton()
    {
        if (RankingManager.Instance == null)
        {
            return;
        }

        // ランキングを削除
        RankingManager.Instance.ResetRanking();

        // 画面表示を更新
        ShowRanking();
    }
}