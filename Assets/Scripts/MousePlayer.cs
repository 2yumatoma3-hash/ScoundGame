using UnityEngine;
using UnityEngine.InputSystem;

public class MousePlayer : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 0.03f;
    [SerializeField] private GameUI gameUI;

    private Rigidbody rb;
    private Vector3 startPosition;
    private float inputStartTime;
    private Vector2 mouseDelta;
    private bool canMove = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        startPosition = transform.position;

        rb.useGravity = false;
        rb.isKinematic = false;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.constraints = RigidbodyConstraints.FreezeRotation;

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        inputStartTime = Time.time + 0.2f;
    }

    void Update()
    {
        if (!canMove)
            return;

        if (Time.time < inputStartTime)
        {
            if (Mouse.current != null)
                Mouse.current.delta.ReadValue();

            return;
        }

        if (Mouse.current != null)
        {
            mouseDelta = Mouse.current.delta.ReadValue();
        }
    }

    void FixedUpdate()
    {
        if (!canMove)
            return;

        Vector3 move = new Vector3(
            mouseDelta.x,
            0f,
            mouseDelta.y
        ) * moveSpeed;

        rb.MovePosition(rb.position + move);
    }

    public void StartMove()
    {
        canMove = true;
        inputStartTime = Time.time + 0.2f;
    }

    public void StopMove()
    {
        canMove = false;

        mouseDelta = Vector2.zero;

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }
}