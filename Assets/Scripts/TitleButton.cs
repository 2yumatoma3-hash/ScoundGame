using UnityEngine;
using UnityEngine.SceneManagement;


public class TitleButton : MonoBehaviour
{


    // GOALボタン
    public void NextScene()
    {
        SceneManager.LoadScene("Title");
    }
}

