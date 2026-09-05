using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameUI : MonoBehaviour
{
    [SerializeField] private GameObject gamePanel;
    [SerializeField] private MouseCursorPlayer mousePlayer;
    [SerializeField] private GameObject goalButton;
    [SerializeField] private GameObject startButton;
    [SerializeField] private float startButtonDelay = 0.5f;

    public bool IsPlaying { get; private set; }


    private void Start()
    {
        // 最初はパネル表示
        gamePanel.SetActive(true);
        startButton.SetActive(true);
        goalButton.SetActive(false);

        // ゲーム停止状態
        IsPlaying = false;

        // マウスカーソル表示
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }


    public void StartGame()
    {
        // パネルを消す
        gamePanel.SetActive(false);
        startButton.SetActive(false);
        goalButton.SetActive(true);

        // ゲーム開始
        IsPlaying = true;

        // プレイヤー操作開始
        mousePlayer.StartMove();
    }


    public void ShowPanel()
    {
        // ゲーム停止
        IsPlaying = false;

        // パネル表示
        startButton.SetActive(false);
        gamePanel.SetActive(true);
        goalButton.SetActive(false);

        // カーソル表示
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        StartCoroutine(ShowStartButtonAfterDelay());
    }
    private IEnumerator ShowStartButtonAfterDelay()
    {
        yield return new WaitForSeconds(startButtonDelay);

        // スタートボタン表示
        startButton.SetActive(true);
    }
}