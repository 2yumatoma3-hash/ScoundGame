using UnityEngine;

public class WallTrigger : MonoBehaviour
{
    [Header("下に沈める壁")]
    [SerializeField] private WallAnimation[] wallsToHide;

    [Header("下から出す壁")]
    [SerializeField] private WallAnimation[] wallsToShow;


    [Header("下に沈めるパネル")]
    [SerializeField] private PanelAnimation[] panelsToHide;

    [Header("下から出すパネル")]
    [SerializeField] private PanelAnimation[] panelsToShow;


    [Header("一度だけ発動")]
    [SerializeField] private bool oneTime = true;


    [Header("壁が動くときの音")]
    [SerializeField] private AudioSource wallSound;


    private bool triggered = false;


    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (oneTime && triggered)
            return;

        triggered = true;


        // =========================
        // 音を鳴らす
        // =========================

        if (wallSound != null)
        {
            wallSound.Play();
        }


        // =========================
        // 壁を沈める
        // =========================

        foreach (WallAnimation wall in wallsToHide)
        {
            if (wall != null)
            {
                wall.HideWall();
            }
        }


        // =========================
        // 壁を出す
        // =========================

        foreach (WallAnimation wall in wallsToShow)
        {
            if (wall != null)
            {
                wall.ShowWall();
            }
        }


        // =========================
        // パネルを沈める
        // =========================

        foreach (PanelAnimation panel in panelsToHide)
        {
            if (panel != null)
            {
                panel.HidePanel();
            }
        }


        // =========================
        // パネルを出す
        // =========================

        foreach (PanelAnimation panel in panelsToShow)
        {
            if (panel != null)
            {
                panel.ShowPanel();
            }
        }
    }


    // =========================
    // リセット
    // =========================

    public void ResetTrigger()
    {
        // 壁を初期位置に戻す

        foreach (WallAnimation wall in wallsToHide)
        {
            if (wall != null)
            {
                wall.ResetWall();
            }
        }

        foreach (WallAnimation wall in wallsToShow)
        {
            if (wall != null)
            {
                wall.ResetWall();
            }
        }


        // パネルを初期位置に戻す

        foreach (PanelAnimation panel in panelsToHide)
        {
            if (panel != null)
            {
                panel.ResetPanel();
            }
        }

        foreach (PanelAnimation panel in panelsToShow)
        {
            if (panel != null)
            {
                panel.ResetPanel();
            }
        }


        triggered = false;
    }
}