using UnityEngine;

public class CircleMove : MonoBehaviour
{
    [Header("円運動設定")]
    [SerializeField] private float radius = 2f;
    [SerializeField] private float speed = 1f;

    private Vector3 center;
    private float angle;

    void Start()
    {
        center = transform.position;
    }

    void Update()
    {
        angle += speed * Time.deltaTime;

        float x = Mathf.Cos(angle) * radius;
        float z = Mathf.Sin(angle) * radius;

        transform.position = center + new Vector3(x, 0f, z);
    }
}