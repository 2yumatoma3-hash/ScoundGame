using UnityEngine;

public class MazeManager : MonoBehaviour
{
    private WallTrigger[] wallTriggers;

    private void Awake()
    {
        wallTriggers = FindObjectsByType<WallTrigger>(
            FindObjectsSortMode.None
        );
    }

    public void ResetMaze()
    {
        foreach (WallTrigger trigger in wallTriggers)
        {
            if (trigger != null)
            {
                trigger.ResetTrigger();
            }
        }
    }
}