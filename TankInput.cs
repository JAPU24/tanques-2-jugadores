using UnityEngine;
using UnityEngine.InputSystem;

public class TankInput : MonoBehaviour
{
    public float speed = 10f;
    public float turnSpeed = 100f;
    private Vector2 moveInput;
    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Este método lo llama el nuevo sistema Input
    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    void FixedUpdate()
    {
        // Movimiento hacia adelante/atrás
        Vector3 move = transform.forward * moveInput.y * speed * Time.fixedDeltaTime;
        rb.MovePosition(rb.position + move);

        // Rotación izquierda/derecha
        float turn = moveInput.x * turnSpeed * Time.fixedDeltaTime;
        Quaternion turnRotation = Quaternion.Euler(0f, turn, 0f);
        rb.MoveRotation(rb.rotation * turnRotation);
    }
}
