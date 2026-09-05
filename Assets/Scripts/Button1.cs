using UnityEngine;
using UnityEngine.SceneManagement;


public class Button1: MonoBehaviour
{


    // GOALボタン
    public void NextScene()
    {
        SceneManager.LoadScene("Stage2");
    }
}

