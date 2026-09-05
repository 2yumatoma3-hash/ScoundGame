using UnityEngine;
using UnityEngine.SceneManagement;


public class Button2 : MonoBehaviour
{


    // GOALボタン
    public void NextScene()
    {
        SceneManager.LoadScene("Stage3");
    }
}

