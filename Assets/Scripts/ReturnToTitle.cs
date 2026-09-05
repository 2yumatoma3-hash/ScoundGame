
using UnityEngine;
using UnityEngine.SceneManagement;

public class ReturnToTitle : MonoBehaviour
{
    public void ReturnTitle()
    {
        SceneManager.LoadScene("Title");
    }
}

