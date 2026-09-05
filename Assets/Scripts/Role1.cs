using UnityEngine;

public class Role1 : MonoBehaviour
{
    private int roleSpeed = 100;

    void Update()
    {
        transform.Rotate(0f, roleSpeed * Time.deltaTime, 0f);
    }
}