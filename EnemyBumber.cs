using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class EnemyBumper : MonoBehaviour
{
    [Header("Movimiento básico")]
    public float moveSpeed = 5f;        // Velocidad de patrulla
    public float bumpForce = 200f;      // Fuerza al empujar un tanque
    public float changeDirInterval = 3f; // Cada cuantos segundos cambia dirección

    private Rigidbody rb;
    private Vector3 direction;
    private float timer;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        PickRandomDirection();
    }

    void Update()
    {
        // Cambiar dirección cada cierto tiempo
        timer += Time.deltaTime;
        if (timer >= changeDirInterval)
        {
            timer = 0f;
            PickRandomDirection();
        }
    }

    void FixedUpdate()
    {
        // Movimiento constante
        Vector3 vel = direction * moveSpeed;
        vel.y = rb.linearVelocity.y;
        rb.linearVelocity = vel;
    }

    void OnCollisionEnter(Collision collision)
    {
        // Si choca con un muro o con algo que no sea jugador, rebota
        if (collision.collider.gameObject.layer != LayerMask.NameToLayer("Players"))
        {
            direction = Vector3.Reflect(direction, collision.contacts[0].normal);
            direction.y = 0f;
            direction.Normalize();
        }

        // Si choca con un tanque, empujón suave
        Rigidbody tankRb = collision.rigidbody;
        if (tankRb != null && tankRb.GetComponent<Tanks.Complete.TankMovement>() != null)
        {
            Vector3 pushDir = (tankRb.position - transform.position).normalized;
            pushDir.y = 0f;
            tankRb.AddForce(pushDir * bumpForce, ForceMode.Impulse);
        }
    }

    void PickRandomDirection()
    {
        direction = new Vector3(Random.Range(-1f, 1f), 0f, Random.Range(-1f, 1f)).normalized;
        if (direction.sqrMagnitude < 0.1f)
            direction = Vector3.forward;
    }
}
