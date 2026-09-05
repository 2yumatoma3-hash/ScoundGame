using UnityEngine;
using TMPro;

public class RankingUI : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI[] rankTexts;


    private void Start()
    {
        ShowRanking();
    }


    public void ShowRanking()
    {
        if (RankingManager.Instance == null)
            return;


        for (int i = 0; i < rankTexts.Length; i++)
        {
            float time =
                RankingManager.Instance.GetRank(i);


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
}